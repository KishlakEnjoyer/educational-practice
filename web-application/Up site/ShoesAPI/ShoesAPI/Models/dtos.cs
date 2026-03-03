namespace ShoesAPI.Models
{
    public class dtos
    {
        public class OrderDto
        {
            public int OrderId { get; set; }
            public string OrderCode { get; set; }
            public DateOnly OrderDate { get; set; }
            public DateOnly? DeliverDate { get; set; }
            public int? PickupId { get; set; }
            public string PickupAddress { get; set; } 
            public int StatusId { get; set; }
            public string StatusName { get; set; }
            public string UserEmail { get; set; }
            public List<OrderGoodDto> OrderGoods { get; set; }
        }

        public class OrderGoodDto
        {
            public string GoodArticle { get; set; }
            public int Count { get; set; }
            public string GoodName { get; set; }
            public decimal GoodPrice { get; set; }
        }
    }
}
