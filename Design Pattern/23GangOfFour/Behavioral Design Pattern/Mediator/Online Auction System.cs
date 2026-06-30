using System;
using System.Collections.Generic;
using System.Linq;

namespace MediatorDesignPattern7;

/// <summary>
/// Consider an online auction system where bidders can bid on an item. 
/// All the communication between bidders and the auctioneer will happen through the auction system (Mediator).
/// 
/// The Mediator pattern, in this case, ensures that bidders don’t need to know about each other, and all interactions are centralized in the Auction mediator. 
/// This makes adding more features or changing bidding rules easier in the future since changes will mostly be in the Auction class.
/// </summary>

// Mediator
public interface IAuctionMediator
{
    void PlaceBid(Bidder bidder, decimal amount);
    void RegisterBidder(Bidder bidder);
    void StartAuction(decimal startPrice);
    void CloseAuction();
}

public class Auction : IAuctionMediator
{
    private decimal _currentPrice;
    private Bidder _highestBidder;
    private List<Bidder> _bidders = new List<Bidder>();

    public void RegisterBidder(Bidder bidder)
    {
        _bidders.Add(bidder);
        bidder.JoinAuction(this);
    }

    public void StartAuction(decimal startPrice)
    {
        _currentPrice = startPrice;
        Console.WriteLine($"Auction started at price: {startPrice}");
    }

    public void PlaceBid(Bidder bidder, decimal amount)
    {
        if (amount > _currentPrice)
        {
            _currentPrice = amount;
            _highestBidder = bidder;
            Console.WriteLine($"{bidder.Name} is the highest bidder with {amount}!");
        }
        else
        {
            Console.WriteLine($"{bidder.Name}'s bid of {amount} is below the current highest bid.");
        }
    }

    public void CloseAuction()
    {
        Console.WriteLine($"Auction closed! {_highestBidder.Name} wins with a bid of {_currentPrice}!");
    }
}

// Colleague
public class Bidder
{
    public string Name { get; private set; }
    private IAuctionMediator _auction;

    public Bidder(string name)
    {
        Name = name;
    }

    public void JoinAuction(IAuctionMediator auction)
    {
        _auction = auction;
    }

    public void Bid(decimal amount)
    {
        _auction.PlaceBid(this, amount);
    }
}

// Testing the Mediator Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        var auction = new Auction();

        var bidderJohn = new Bidder("John");
        var bidderJane = new Bidder("Jane");

        auction.RegisterBidder(bidderJohn);
        auction.RegisterBidder(bidderJane);

        auction.StartAuction(100);
        bidderJohn.Bid(120);
        bidderJane.Bid(130);
        bidderJohn.Bid(140);

        auction.CloseAuction();

        Console.ReadKey();
    }
}