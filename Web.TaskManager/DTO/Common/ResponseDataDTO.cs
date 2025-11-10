namespace Web.TaskManager.DTO.Common
{
   
        public class ResponseDataDTO<T>
        {
            public bool Success { get; set; } = true;
            public string Message { get; set; } = "Thành công";
            public T Data { get; set; }
            /*   public int StatusCode { get; set; } = 200;
               public string ErrorCode { get; set; } = "0";
               public string TraceId { get; set; } = Guid.NewGuid().ToString();*/
            public Metadata Metadata { get; set; }
        }
        public class Metadata
        {
            public int PageIndex { get; set; } //page hiện tại
            public int PageSize { get; set; }// số lượng bảng ghi trả về một trang
            public int Total { get; set; } // tổng số lượng bảng ghi thỏa mãn điều kiện tìm kiếm
            public int PageTotal => PageSize == 0 ? 0 : (int)Math.Ceiling((decimal)Total / PageSize); // tổng số trang được xem nó tính qua tổng số lượng bảng ghi và tổng số lượng bảng ghi trả về một trang
        }
    }

