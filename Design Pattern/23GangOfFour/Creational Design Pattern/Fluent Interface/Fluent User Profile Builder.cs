using System.Collections.Generic;
namespace FluentInterfaceDesignPattern
{
    // Core Classes
    public class UserProfile
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Bio { get; set; }
        public List<string> Interests { get; private set; } = new List<string>();
        public Dictionary<string, string> SocialLinks { get; private set; } = new Dictionary<string, string>();
    }

    // Fluent User Profile Builder
    public class UserProfileBuilder
    {
        private readonly UserProfile _profile = new UserProfile();

        public UserProfileBuilder Named(string name)
        {
            _profile.Name = name;
            return this;
        }

        public UserProfileBuilder WithEmail(string email)
        {
            _profile.Email = email;
            return this;
        }

        public UserProfileBuilder WithBio(string bio)
        {
            _profile.Bio = bio;
            return this;
        }

        public UserProfileBuilder AddInterest(string interest)
        {
            _profile.Interests.Add(interest);
            return this;
        }

        public UserProfileBuilder WithSocialLink(string platform, string link)
        {
            _profile.SocialLinks[platform] = link;
            return this;
        }

        public UserProfile Build()
        {
            return _profile;
        }
    }

    // Usage
    //Testing the Fluent Interface Design Pattern
    public class Program6
    {
        public static void Main1()
        {
            var userProfile = new UserProfileBuilder()
            .Named("Pranaya Rout")
            .WithEmail("pranaya@dotnettutorials.com")
            .WithBio("Software Developer at XYZ.")
            .AddInterest("Coding")
            .AddInterest("Hiking")
            .WithSocialLink("Twitter", "https://twitter.com/RoutPranaya")
            .WithSocialLink("LinkedIn", "https://www.linkedin.com/in/pranaya-rout/")
            .Build();

            Console.WriteLine($"Name: {userProfile.Name}");
            Console.WriteLine($"Bio: {userProfile.Bio}");
            Console.WriteLine($"Interests: {string.Join(", ", userProfile.Interests)}");
            // And so on...

            Console.ReadKey();
        }
    }
}