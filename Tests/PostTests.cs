using System.Net;
using System.Net.Http.Json;
using NUnit.Framework;

namespace ApiTests;

public class PostTests
{
    private HttpClient client = null!;

    [SetUp]
    public void SetUp()
    {
        client = new HttpClient();
        client.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");
    }

    [TearDown]
    public void TearDown()
    {
        client.Dispose();
    }

    [TestCase(1, 1)]
    [TestCase(11, 2)]
    [TestCase(100, 10)]
    public async Task GetPost(int id, int userId)
    {
        using var response = await client.GetAsync($"posts/{id}");
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var post = await response.Content.ReadFromJsonAsync<Post>();
        Assert.That(post, Is.Not.Null);
        Assert.That(post!.Id, Is.EqualTo(id));
        Assert.That(post.UserId, Is.EqualTo(userId));
        Assert.That(post.Title, Is.Not.Empty);
        Assert.That(post.Body, Is.Not.Empty);
    }

    [Test]
    public async Task GetNonExistingPost()
    {
        using var response = await client.GetAsync("posts/999999");
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task CreatePost()
    {
        var data = new { userId = 1, title = "New post", body = "Test message" };
        using var response = await client.PostAsJsonAsync("posts", data);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        var post = await response.Content.ReadFromJsonAsync<Post>();
        Assert.That(post, Is.Not.Null);
        Assert.That(post!.Id, Is.GreaterThan(0));
        Assert.That(post.UserId, Is.EqualTo(data.userId));
        Assert.That(post.Title, Is.EqualTo(data.title));
        Assert.That(post.Body, Is.EqualTo(data.body));
    }
}

public class Post
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string? Title { get; set; }
    public string? Body { get; set; }
}
