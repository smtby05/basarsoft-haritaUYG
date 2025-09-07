namespace basar
{
    public class ApiResponse<T>
    {
        public T Data { get; private set; }
        public bool IsSuccess { get; private set; }
        public string Message { get; private set; }
        public int StatusCode { get; private set; }

        // Bu private constructor, static metotların nesne oluşturmasını sağlar.
        private ApiResponse(T data, bool isSuccess, string message, int statusCode)
        {
            Data = data;
            IsSuccess = isSuccess;
            Message = message;
            StatusCode = statusCode;
        }

        // Başarılı durumlar için yardımcı metot
        public static ApiResponse<T> Success(T data, int statusCode, string message = null)
        {
            return new ApiResponse<T>(data, true, message, statusCode);
        }

        // Başarısız durumlar için yardımcı metot
        public static ApiResponse<T> Fail(string errorMessage, int statusCode)
        {
            // Hata durumunda Data null olur.
            return new ApiResponse<T>(default, false, errorMessage, statusCode);
        }

        // Yeni kayıt oluşturma (201 Created) için yardımcı metot
        public static ApiResponse<T> Create(T data, int statusCode, string message = null)
        {
            return new ApiResponse<T>(data, true, message, statusCode);
        }
    }
}