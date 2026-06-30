using System;
using System.Collections.Generic;

namespace ObserverDesignPattern7;

/// <summary>
/// In a news publishing system, subscribers may be interested in getting updates on specific topics. 
/// When a new article related to a topic they’ve subscribed to gets published, they should be notified.
/// </summary>


public class Program
{
    public static void Main1()
    {
        NewsPublisher techCrunch = new NewsPublisher();

        Subscriber Pranaya = new Subscriber("Pranaya");
        Subscriber Kumar = new Subscriber("Kumar");
        Subscriber Rout = new Subscriber("Rout");
        Subscriber Hina = new Subscriber("Hina");

        //AddSubscriber
        techCrunch.AddSubscriber("Tech", Pranaya);
        techCrunch.AddSubscriber("Finance", Kumar);
        techCrunch.AddSubscriber("Tech", Rout);
        techCrunch.AddSubscriber("Sports", Rout);
        techCrunch.AddSubscriber("Sports", Hina);

        //RemoveSubscriber
        techCrunch.RemoveSubscriber("Sports", Hina);

        // A new tech article is published
        techCrunch.Publish(new Article { Title = "Chandrayaan-3 Launched to Moon", Topic = "Tech" });

        // A new finance article is published
        techCrunch.Publish(new Article { Title = "Stock Market Hits All Time High", Topic = "Finance" });

        // A new finance article is published
        techCrunch.Publish(new Article { Title = "Cricked World Cup in 2023", Topic = "Sports" });
        Console.ReadKey();
    }
}

// Observer Interface
public interface ISubscriber
{
    void Notify(Article article);
}

// Concrete Observer: Subscriber
public class Subscriber : ISubscriber
{
    public string SubscriberName { get; private set; }

    public Subscriber(string name)
    {
        SubscriberName = name;
    }

    public void Notify(Article article)
    {
        Console.WriteLine($"{SubscriberName} received a new article! Title: {article.Title} - Topic: {article.Topic}");
    }
}

// Subject Interface
public interface INewsPublisher
{
    void AddSubscriber(string topic, ISubscriber subscriber);
    void RemoveSubscriber(string topic, ISubscriber subscriber);
    void Publish(Article article);
}

// Concrete Subject: NewsPublisher
public class NewsPublisher : INewsPublisher
{
    private Dictionary<string, List<ISubscriber>> topicSubscribers = new Dictionary<string, List<ISubscriber>>();

    public void AddSubscriber(string topic, ISubscriber subscriber)
    {
        if (!topicSubscribers.ContainsKey(topic))
        {
            topicSubscribers[topic] = new List<ISubscriber>();
        }
        topicSubscribers[topic].Add(subscriber);
    }

    public void RemoveSubscriber(string topic, ISubscriber subscriber)
    {
        if (topicSubscribers.ContainsKey(topic))
        {
            topicSubscribers[topic].Remove(subscriber);
        }
    }

    public void Publish(Article article)
    {
        if (topicSubscribers.ContainsKey(article.Topic))
        {
            foreach (var subscriber in topicSubscribers[article.Topic])
            {
                subscriber.Notify(article);
            }
        }
    }
}

public class Article
{
    public string Title { get; set; }
    public string Topic { get; set; }
}