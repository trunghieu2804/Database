using System;
using System.Collections.Generic;

namespace MediatorDesignPattern8;

/// <summary>
/// Employers can post job vacancies in a job portal, and job seekers can apply. 
/// The portal acts as a mediator, facilitating the interaction between job seekers and employers.
/// </summary>

// Mediator
public interface IJobPortal
{
    void PostJob(Employer employer, string jobDescription);
    void Apply(JobSeeker seeker, string jobDescription);
}

public class JobPortal : IJobPortal
{
    private Dictionary<string, Employer> _jobs = new Dictionary<string, Employer>();

    public void PostJob(Employer employer, string jobDescription)
    {
        _jobs[jobDescription] = employer;
        Console.WriteLine($"{employer.Name} posted a job: {jobDescription}");
    }

    public void Apply(JobSeeker seeker, string jobDescription)
    {
        if (_jobs.TryGetValue(jobDescription, out Employer employer))
        {
            Console.WriteLine($"{seeker.Name} applied for {employer.Name}'s job: {jobDescription}");
            employer.ReceiveApplication(seeker, jobDescription);
        }
    }
}

// Colleague
public class Employer
{
    public string Name { get; private set; }
    private IJobPortal _portal;

    public Employer(string name, IJobPortal portal)
    {
        Name = name;
        _portal = portal;
    }

    public void PostJob(string description)
    {
        _portal.PostJob(this, description);
    }

    public void ReceiveApplication(JobSeeker seeker, string jobDescription)
    {
        Console.WriteLine($"Received an application from {seeker.Name} for job: {jobDescription}");
    }
}

public class JobSeeker
{
    public string Name { get; private set; }
    private IJobPortal _portal;

    public JobSeeker(string name, IJobPortal portal)
    {
        Name = name;
        _portal = portal;
    }

    public void Apply(string jobDescription)
    {
        _portal.Apply(this, jobDescription);
    }
}

// Testing the Mediator Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        // Usage
        var jobPortal = new JobPortal();

        var employer = new Employer("TechCorp", jobPortal);
        var jobSeeker = new JobSeeker("John", jobPortal);

        employer.PostJob("Software Engineer");
        jobSeeker.Apply("Software Engineer");

        Console.ReadKey();
    }
}