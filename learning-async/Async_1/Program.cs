async Task GetSomeWebStuff() {
    string url = "www.google.com";
    var client = new HttpClient();
    var page_contents = await client.GetStringAsync(url);
    Console.WriteLine(page_contents);
    Console.WriteLine("is this thing on?");
}

Console.WriteLine("Hello, World!");

var pageContentsTask = GetSomeWebStuff();
Console.WriteLine("ready for user input");

