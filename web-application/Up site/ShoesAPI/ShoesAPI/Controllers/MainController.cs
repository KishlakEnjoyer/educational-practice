using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoesAPI.Models;
using System.Globalization;
using static ShoesAPI.Models.dtos;

namespace ShoesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MainController : ControllerBase
    {
        [HttpPost("Authorization")]
        public IActionResult Auth(UserResponse userResp)
        {
            using var context = new UpDemoContext();

            var currUser = context.Users
                .Include(u => u.Role)
                .Include(u => u.Orders)
                .FirstOrDefault(u => u.UserMail == userResp.UserMail);

            if (currUser == null || userResp.Password != currUser.Password)
            {
                return BadRequest("Неверные данные");
            }

            return Ok(currUser);
        }

        [HttpGet("GetUsers")]
        public IActionResult GetUsers()
        {
            using var context = new UpDemoContext();
            var users = context.Users
                .Select(u => new
                {
                    u.UserMail,
                    u.Surname,
                    u.Name,
                    u.RoleId
                })
                .ToList();

            return Ok(users);
        }

        [HttpGet("GetAllGoods")]
        public IActionResult GetAllGoods()
        {
            using var context = new UpDemoContext();

            var goods = context.Goods
                .Include(g => g.Supplier)
                .Include(g => g.Manufacturer)
                .Include(g => g.Category)
                .Include(g => g.Unit)
                .ToList();

            return Ok(goods.Count == 0 ? (object)NotFound("Нет товаров") : Ok(goods));
        }

        [HttpGet("GetGoodsWithFilters")]
        public IActionResult GetGoodsWithFilters(
            [FromQuery] string? searchTerm = null,
            [FromQuery] int? supplierId = null,
            [FromQuery] string? sortBy = null)
        {
            using var context = new UpDemoContext();

            var query = context.Goods
                .Include(g => g.Supplier)
                .Include(g => g.Manufacturer)
                .Include(g => g.Category)
                .Include(g => g.Unit)
                .Where(g => g.GoodStatus == 1)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(g =>
                    g.GoodName.Contains(searchTerm) ||
                    g.GoodDescription.Contains(searchTerm));
            }

            if (supplierId.HasValue)
            {
                query = query.Where(g => g.SupplierId == supplierId.Value);
            }

            if (!string.IsNullOrEmpty(sortBy))
            {
                if (sortBy == "desc")
                {
                    query = query.OrderByDescending(g => g.GoodsActualCount);
                }
                else if (sortBy == "asc")
                {
                    query = query.OrderBy(g => g.GoodsActualCount);
                }
            }

            var goods = query.ToList();
            return Ok(goods);
        }

        [HttpGet("GetSuppliers")]
        public IActionResult GetSuppliers()
        {
            using var context = new UpDemoContext();
            var suppliers = context.Suppliers.ToList();
            return Ok(suppliers);
        }

        [HttpGet("GetOrders")]
        public IActionResult GetOrders()
        {
            var orders = UpDemoContext.getContext.Orders
                .Include(o => o.OrderGoods)
                    .ThenInclude(og => og.GoodArticleNavigation)
                .Include(o => o.Pickup)
                .Include(o => o.Status)
                .Include(o => o.UserEmailNavigation)
                .ToList();

            var orderDtos = orders.Select(o => new OrderDto
            {
                OrderId = o.OrderId,
                OrderCode = o.OrderCode,
                OrderDate = (DateOnly)o.OrderDate,
                DeliverDate = o.DeliverDate,
                PickupId = o.PickupId,
                PickupAddress = o.Pickup != null
                    ? $"{o.Pickup.PickupCity}, {o.Pickup.PickupStreet}, {o.Pickup.PickupNumHouse}" +
                      (!string.IsNullOrEmpty(o.Pickup.PickupIndex) ? $" (Индекс: {o.Pickup.PickupIndex})" : "")
                    : "Адрес не указан",
                StatusId = (int)o.StatusId,
                StatusName = o.Status?.StatusName,
                UserEmail = o.UserEmail,
                OrderGoods = o.OrderGoods.Select(og => new OrderGoodDto
                {
                    GoodArticle = og.GoodArticle,
                    Count = (int)og.Count,
                    GoodName = og.GoodArticleNavigation?.GoodName,
                    GoodPrice = (decimal)(og.GoodArticleNavigation?.GoodPrice ?? 0)
                }).ToList()
            }).ToList();

            return Ok(orderDtos);
        }

        [HttpGet("GetCartForUser")]
        public IActionResult GetCartForUser(string mailUser)
        {
            using var context = new UpDemoContext();

            var user = context.Users.FirstOrDefault(u => u.UserMail == mailUser);

            if (user == null)
                return BadRequest("Пользователь не найден");

            var cartItems = context.Carts
                .Include(c => c.Good)
                    .ThenInclude(g => g.Supplier)
                .Include(c => c.Good)
                    .ThenInclude(g => g.Manufacturer)
                .Include(c => c.Good)
                    .ThenInclude(g => g.Category)
                .Where(c => c.UserEmail == mailUser)
                .ToList();

            return Ok(cartItems);
        }

        [HttpGet("GetOrdersForUser")]
        public IActionResult GetOrdersForUser(string mailUser)
        {
            var orders = UpDemoContext.getContext.Orders
                .AsNoTracking()
                .Where(o => o.UserEmail == mailUser)
                .Include(o => o.OrderGoods)
                    .ThenInclude(og => og.GoodArticleNavigation)
                .Include(o => o.Pickup)
                .Include(o => o.Status)
                .ToList();

            var orderDtos = orders.Select(o => new OrderDto
            {
                OrderId = o.OrderId,
                OrderCode = o.OrderCode,
                OrderDate = (DateOnly)o.OrderDate,
                DeliverDate = o.DeliverDate,
                PickupId = o.PickupId,
                PickupAddress = o.Pickup != null
                    ? $"{o.Pickup.PickupCity}, {o.Pickup.PickupStreet}, {o.Pickup.PickupNumHouse}" +
                      (!string.IsNullOrEmpty(o.Pickup.PickupIndex) ? $" (Индекс: {o.Pickup.PickupIndex})" : "")
                    : "Адрес не указан",
                StatusId = (int)o.StatusId,
                StatusName = o.Status.StatusName,
                OrderGoods = o.OrderGoods.Select(og => new OrderGoodDto
                {
                    GoodArticle = og.GoodArticle,
                    Count = (int)og.Count,
                    GoodName = og.GoodArticleNavigation?.GoodName,
                    GoodPrice = (decimal)(og.GoodArticleNavigation?.GoodPrice ?? 0)
                }).ToList()
            }).ToList();

            return Ok(orderDtos);
        }

        [HttpGet("GetPickupPoints")]
        public IActionResult GetPickupPoints()
        {
            using var context = new UpDemoContext();
            return Ok(context.PickupPoints.ToList());
        }

        [HttpGet("GetOrderStatuses")]
        public IActionResult GetOrderStatuses()
        {
            using var context = new UpDemoContext();
            return Ok(context.OrderStatuses.ToList());
        }


        [HttpPost("AddGood")]
        public IActionResult AddGood([FromBody] Good good)
        {
            try
            {
                using var context = new UpDemoContext();
                context.Goods.Add(good);
                context.SaveChanges();
                return Ok(good);
            }
            catch (Exception ex)
            {
                return BadRequest($"Ошибка: {ex.Message}");
            }
        }

        [HttpPost("AddGoodToCart")]
        public IActionResult AddGoodToCart(string mailUser, string goodArticle)
        {
            using var context = new UpDemoContext();

            var user = context.Users.FirstOrDefault(u => u.UserMail == mailUser);
            if (user == null)
                return BadRequest("Пользователь не найден");

            var good = context.Goods.FirstOrDefault(g => g.GoodArticle == goodArticle);
            if (good == null)
                return BadRequest("Товар не найден");

            var cartItem = context.Carts
                .FirstOrDefault(c => c.UserEmail == mailUser && c.GoodId == goodArticle);

            if (cartItem != null)
            {
                cartItem.Count += 1;
                context.Carts.Update(cartItem);
            }
            else
            {
                cartItem = new Cart
                {
                    UserEmail = mailUser,
                    GoodId = goodArticle,
                    Count = 1
                };
                context.Carts.Add(cartItem);
            }

            context.SaveChanges();
            return Ok("Товар добавлен в корзину");
        }

        [HttpPost("RemoveGoodFromCart")]
        public IActionResult RemoveGoodFromCart(string mailUser, string goodArticle)
        {
            using var context = new UpDemoContext();

            var cartItem = context.Carts
                .FirstOrDefault(c => c.UserEmail == mailUser && c.GoodId == goodArticle);

            if (cartItem == null)
                return BadRequest("Товар не найден в корзине");

            if (cartItem.Count > 1)
            {
                cartItem.Count -= 1;
                context.Carts.Update(cartItem);
            }
            else
            {
                context.Carts.Remove(cartItem);
            }

            context.SaveChanges();
            return Ok("Товар удалён из корзины");
        }

        [HttpPost("OrderByUser")]
        public IActionResult OrderByUser(string mailUser, int pickup_id)
        {
            using var context = new UpDemoContext();

            var user = context.Users.FirstOrDefault(u => u.UserMail == mailUser);
            if (user == null)
                return BadRequest(new { message = "Пользователь не найден" });

            var cartItems = context.Carts
                .Include(c => c.Good)
                .Where(c => c.UserEmail == mailUser)
                .ToList();

            if (cartItems.Count == 0)
                return BadRequest(new { message = "Корзина пуста" });

            foreach (var cartItem in cartItems)
            {
                if (cartItem.Good.GoodsActualCount < cartItem.Count)
                    return BadRequest(new { message = $"Недостаточно товара: {cartItem.Good.GoodName}" });

                if (cartItem.Good.GoodStatus != 1)
                    return BadRequest(new { message = $"Товар недоступен: {cartItem.Good.GoodName}" });
            }

            var newOrder = new Order
            {
                UserEmail = mailUser,
                OrderDate = DateOnly.FromDateTime(DateTime.Now),
                DeliverDate = DateOnly.FromDateTime(DateTime.Now.AddDays(7)),
                StatusId = 2,
                OrderCode = $"{new Random().Next(100, 999)}",
                PickupId = pickup_id
            };

            context.Orders.Add(newOrder);

            context.SaveChanges();

            foreach (var cartItem in cartItems)
            {
                context.OrderGoods.Add(new OrderGood
                {
                    OrderId = newOrder.OrderId, 
                    GoodArticle = cartItem.GoodId,
                    Count = cartItem.Count
                });

                cartItem.Good.GoodsActualCount -= cartItem.Count;
                context.Goods.Update(cartItem.Good);
            }

            context.Carts.RemoveRange(cartItems);

            context.SaveChanges();

            return Ok(new
            {
                success = true,
                orderId = newOrder.OrderId,
                orderCode = newOrder.OrderCode,
                message = "Заказ успешно оформлен"
            });
        }

        [HttpPost("ClearCart")]
        public IActionResult ClearCart(string mailUser)
        {
            using var context = new UpDemoContext();

            var cartItems = context.Carts
                .Where(c => c.UserEmail == mailUser)
                .ToList();

            context.Carts.RemoveRange(cartItems);
            context.SaveChanges();
            return Ok("Корзина очищена");
        }



        [HttpPut("UpdateGood/{goodArticle}")]
        public IActionResult UpdateGood(string goodArticle, [FromBody] Good updatedGood)
        {
            using var context = new UpDemoContext();
            var existingGood = context.Goods.Find(goodArticle);
            if (existingGood == null)
            {
                return NotFound("Товар не найден");
            }

            try
            {
                existingGood.GoodName = updatedGood.GoodName;
                existingGood.GoodDescription = updatedGood.GoodDescription;
                existingGood.GoodsActualCount = updatedGood.GoodsActualCount;
                existingGood.GoodDiscount = updatedGood.GoodDiscount;
                existingGood.GoodPrice = updatedGood.GoodPrice;
                existingGood.GoodImage = updatedGood.GoodImage;
                existingGood.GoodStatus = updatedGood.GoodStatus;
                existingGood.SupplierId = updatedGood.SupplierId;
                existingGood.ManufacturerId = updatedGood.ManufacturerId;
                existingGood.CategoryId = updatedGood.CategoryId;
                existingGood.UnitId = updatedGood.UnitId;

                context.SaveChanges();
                return Ok(existingGood);
            }
            catch (Exception ex)
            {
                return BadRequest($"Ошибка: {ex.Message}");
            }
        }

        [HttpDelete("DeleteGood/{goodArticle}")]
        public IActionResult DeleteGood(string goodArticle)
        {
            using var context = new UpDemoContext();
            var good = context.Goods.Find(goodArticle);
            if (good == null)
            {
                return NotFound("Товар не найден");
            }

            try
            {
                good.GoodStatus = 0;
                context.Goods.Update(good);
                //context.Goods.Remove(good);
                context.SaveChanges();
                return Ok("Товар удалён");
            }
            catch (Exception ex)
            {
                return BadRequest($"Ошибка: {ex.Message}");
            }
        }


    }
}