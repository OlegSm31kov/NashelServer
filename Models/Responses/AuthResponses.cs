namespace NashelServer.Models.Responses
{
    public class BaseResponse<T>
    {
        public T Data { get; }
        public string Error { get; }

        public BaseResponse(T data, string error)
        {
            Data = data;
            Error = error;
        }
    }

    public class LoginUserResponse
    {
        public string Token { get; }

        public LoginUserResponse(string token)
        {
            Token = token;
        }
    }

    public class RegisterUserResponse
    {
        public string Token { get; }

        public RegisterUserResponse(string token)
        {
            Token = token;
        }
    }

}
