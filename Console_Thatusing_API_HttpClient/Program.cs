  // See https://aka.ms/new-console-template for more information
using Console_Thatusing_API_Testing;
using Newtonsoft.Json;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;


Console.WriteLine("Hello, World!");
Start:
Console.WriteLine("-----------------------------------------------------------------------------------------------------");
Console.WriteLine("1.For view users");
Console.WriteLine("2.For create user");
Console.WriteLine("3.For update user");
Console.WriteLine("4.For delete user");
Console.WriteLine("5.For exit");
Console.WriteLine("-----------------------------------------------------------------------------------------------------");
Console.WriteLine("Enter your choice:");


int choice = Convert.ToInt32(Console.ReadLine());


if (choice == 1)
{
    HttpClient client = new HttpClient();
    HttpResponseMessage response = await client.GetAsync("https://localhost:7176/api/user");
    if (response.IsSuccessStatusCode)
    {
        string content = await response.Content.ReadAsStringAsync();
        //var users = JsonConvert.DeserializeObject<List<UserModel>>(data);
        var users = JsonConvert.DeserializeObject<List<UserModel>>(content);//json string from to c# object
        
        foreach (var user in users)
        {
            Console.WriteLine($"{user.Id}.   UserName: {user.UserName}  Password: {user.Password}");
        }
    }
    //Console.ReadLine();
}
else if (choice == 2)
{
    Console.WriteLine("Enter username");
    string usernmae = Console.ReadLine();
    Console.WriteLine("Enter password");
    string password = Console.ReadLine();

    UserCreateRequestModel RequestModel = new UserCreateRequestModel()
    {
        Username = usernmae,
        Password = password
    };
    string jsonFormat = JsonConvert.SerializeObject(RequestModel);
    var StringContent = new StringContent(jsonFormat,Encoding.UTF8, "application/json");
    HttpClient client = new HttpClient();
    HttpResponseMessage response = await client.PostAsync("https://localhost:7176/api/user",StringContent);
    if (response.IsSuccessStatusCode)
    {
        string content = await response.Content.ReadAsStringAsync();
       
        var responseModel = JsonConvert.DeserializeObject<UserCreateResponseModel>(content);//json string from to c# object
        Console.WriteLine(responseModel.Message);
      
    }

}
else if (choice == 3)
{
    Console.WriteLine("Enter user id");
    int userId = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("Enter username");
    string usernmae = Console.ReadLine();
    Console.WriteLine("Enter password");
    string password = Console.ReadLine();

    UserPatchRequestModel RequestModel = new UserPatchRequestModel()
    {
        Username = usernmae,
        Password = password
    };
    string jsonFormat = JsonConvert.SerializeObject(RequestModel);
    var StringContent = new StringContent(jsonFormat, Encoding.UTF8, "application/json");
    HttpClient client = new HttpClient();
    HttpResponseMessage response = await client.PatchAsync($"https://localhost:7176/api/user/{userId}", StringContent);
    if (response.IsSuccessStatusCode)
    {
        string content = await response.Content.ReadAsStringAsync();

        var responseModel = JsonConvert.DeserializeObject<UserPatchResponseModel>(content);//json string from to c# object
        Console.WriteLine(responseModel.Message);

    }
}
else if (choice == 4)
{
    Console.WriteLine("Enter user ID");
    int userId = Convert.ToInt32(Console.ReadLine());
    HttpClient client = new HttpClient();
    HttpResponseMessage response = await client.DeleteAsync($"https://localhost:7176/api/user/{userId}");
    if (response.IsSuccessStatusCode)
    {
        string content = await response.Content.ReadAsStringAsync();
        //var users = JsonConvert.DeserializeObject<List<UserModel>>(data);
        var responseModel = JsonConvert.DeserializeObject<UserDeleteResponseModel>(content);//json string from to c# object
        Console.WriteLine(responseModel.Message);


    }
}

else
{
    goto Exit;
}

goto Start;

Exit:
Console.WriteLine("Exiting..." );
Console.WriteLine("Press any key to continue...");
Console.ReadKey();
