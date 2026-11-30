namespace Asp_dotnte_Web_Api_Test.Model;

public class UserRequestModels
{
}

public class UserCreateRequestModel
{
    public string Username { get; set; }
    public string Password { get; set; }
}

public class UserCreateResponseModel
{
    public int Id { get; set; }
    public bool IsSuccess { get; set; }
    public string Message { get; set; }
}


public class UserDeleteRequestModel
{

    public int Id { get; set; }
}

public class UserDeleteResponseModel
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; }

}

public class UserEditRequestModel
{
    public int Id { get; set; }
}

public class UserEditResponseModel
{
    public int Id { get; set; }
    public string Username { get; set; }
    public bool IsSuccess { get; set; }
    public string Message { get; set; }
}

public class UserPatchRequestModel
{
    
    public string? Username { get; set; }
    public string? Password { get; set; }
}

public class UserPatchResponseModel
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; }
}
