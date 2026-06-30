using System;
using System.Collections.Generic;

namespace IteratorDesignPattern6;

/// <summary>
/// Imagine a social media application where users have various posts: text updates, images, videos, and shared links. 
/// As a user, when you open the application, you want to see an aggregated feed of these posts, and you should be able to scroll through them seamlessly, regardless of their type.
/// </summary>


//Define the Post
public abstract class Post
{
    public string Author { get; set; }
    public DateTime Date { get; set; }
}

public class TextUpdate : Post
{
    public string Text { get; set; }
}

public class ImagePost : Post
{
    public string ImageURL { get; set; }
}

public class VideoPost : Post
{
    public string VideoURL { get; set; }
}

public class LinkShare : Post
{
    public string Link { get; set; }
}

//Define the Iterator and Aggregate interfaces
public interface IIterator<T>
{
    bool HasNext();
    T Next();
}

public interface IAggregate<T>
{
    IIterator<T> CreateIterator();
}

//Implement the Feed
public class Feed : IAggregate<Post>
{
    private List<Post> _posts = new List<Post>();

    public void AddPost(Post post)
    {
        _posts.Add(post);
    }

    public IIterator<Post> CreateIterator()
    {
        return new FeedIterator(this);
    }

    private class FeedIterator : IIterator<Post>
    {
        private Feed _feed;
        private int _currentIndex = 0;

        public FeedIterator(Feed feed)
        {
            _feed = feed;
        }

        public bool HasNext()
        {
            return _currentIndex < _feed._posts.Count;
        }

        public Post Next()
        {
            return _feed._posts[_currentIndex++];
        }
    }
}

//Client Code
public class Program
{
    static void Main1()
    {
        var userFeed = new Feed();

        userFeed.AddPost(new TextUpdate { Author = "Pranaya", Date = DateTime.Now, Text = "Welcome to Dot Net Tutorials" });
        userFeed.AddPost(new ImagePost { Author = "Kumar", Date = DateTime.Now, ImageURL = "Path/Image.jpg" });
        userFeed.AddPost(new VideoPost { Author = "Roit", Date = DateTime.Now, VideoURL = "Path/Video.mp4" });

        var iterator = userFeed.CreateIterator();

        while (iterator.HasNext())
        {
            var post = iterator.Next();
            if (post is TextUpdate textPost)
            {
                Console.WriteLine($"{textPost.Author}: {textPost.Text}");
            }
            else if (post is ImagePost imgPost)
            {
                Console.WriteLine($"{imgPost.Author} shared an image: {imgPost.ImageURL}");
            }
            else if (post is VideoPost videoPost)
            {
                Console.WriteLine($"{videoPost.Author} shared a video: {videoPost.VideoURL}");
            }
        }

        Console.ReadLine();
    }
}