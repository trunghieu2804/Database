# Design Pattern

1. What are Design Patterns?
    - Design Patterns are documented and tested solutions for recurring problems in a given context.
    - Design patterns are reusable solutions to common problems that occur in software design.

2. Types of Design Patterns
    1. Creational Design Pattern (Object Creation and Initialization)
        - The Creational Design Pattern deals with Object Creation and Initialization.
        - The Creational Design Pattern helps us to centralize the object creation and initialization logic, and depending upon the condition, it will create and initialize the appropriate object and return that object to the client.
        - For example, if we have a huge project, a huge project means we have a lot of classes, and a lot of classes means we are dealing with many objects. So we need to create different objects (like new Customer(), new Product(), new Invoice(), etc.) based on some conditions.

        - Creational Design Patterns: Singleton, Factory, Builder, Prototype, Fluent Interface, Factory Method, and Abstract Factory.

        1. Singleton Design Pattern: The Singleton Design Pattern ensures that a class has only one instance and provides a global point of access to that instance. This pattern is useful for situations where exactly one instance is needed to coordinate actions across the system, such as a connection pool or configuration settings.

        2. Factory Method Design Pattern: The Factory Method Design Pattern provides an interface for creating objects in a superclass but allows subclasses to alter the type of objects that will be created. This pattern is useful when a class cannot anticipate the class of objects it must create or when subclasses want to specify the objects it creates. 

        3. Abstract Factory Design Pattern: The Abstract Factory Design Pattern provides an interface for creating families of related or dependent objects without specifying their concrete classes. Typically, the pattern uses factory methods to do the instantiation and can deliver families of related objects.

        4. Prototype Design Pattern: The Prototype Design Pattern specifies the kinds of objects to create using a prototypical instance. New objects are created by copying this prototype. It is useful when creating objects directly from a prototype is more efficient than performing an instantiation following a standard method.

        5. Builder Design Pattern: The Builder Design Pattern separates the construction of a complex object from its representation, allowing the same construction process to create different representations. This is ideal for creating complex objects that require a lot of steps to construct or need many optional and mandatory parts.

    2. Structural Design Pattern (Structural Changes of Classes, and Interfaces, and the Relationship Between Classes)
        - The Structural Design Pattern is used to Manage the Structure of Classes and Interfaces and the Relationship Between the Classes and Interfaces.

        - Structural Design Patterns: Adapter, Facade, Decorator, Composite, Proxy, Flyweight, and Bridge.
        - These patterns concern how classes and objects can be composed to form larger structures. They help ensure that the entire structure doesn’t need to change when one part of a system changes.

        1. Adapter Pattern: The Adapter Design Pattern allows objects with incompatible interfaces to collaborate. It’s commonly used when existing classes need to be used and modifying their interfaces isn’t an option, such as when dealing with third-party or legacy systems.

        2. Bridge Pattern: The Bridge Design Pattern separates an abstraction from its implementation so that the two can vary independently. This is useful when both the interface and underlying implementations can have multiple variants and should be interchangeable.

        3. Composite Pattern: The Composite Design Pattern allows us to compose objects into tree structures to represent part-whole hierarchies. It lets clients treat individual objects and compositions uniformly, ideal for graphical applications or file systems where objects might contain other objects.

        4. Decorator Pattern: The Decorator Design Pattern adds new functionalities to objects dynamically by placing these objects inside special wrapper objects that contain the behaviors. This is useful in C# when we want to add features to objects without subclassing.

        5. Facade Pattern: The Facade Design Pattern provides a simplified interface to a complex subsystem. It is used to provide a cleaner API over a set of interfaces in a subsystem.

        6. Flyweight Pattern: The Flyweight Design Pattern minimizes memory use by sharing as much data as possible with similar objects. It is useful when a program requires a large number of objects with similar states.

        7. Proxy Pattern: The Proxy Design Pattern provides a surrogate or placeholder for another object to control access to it. This is useful for managing operations on expensive resources or operations that require security.

    3. Behavioral Design Pattern (Communication Between Objects).
        - Behavioral Design Patterns deal with the Communication Between Classes and Objects.
        - For example, you have an Invoice class that currently applies taxes as 18%. Tomorrow, if you have to add another extra tax. That means you are changing the behavior of a class.

        - Behavioral Design Patterns: Chain of Responsibility, Command,  Observer, Iterator, State, Template Method, Visitor, Strategy, Mediator, Memento, and Interpreter Design Pattern.

        1. Chain of Responsibility Pattern: The Chain of Responsibility Design Pattern allows an object to send commands without knowing which object will receive and handle them. Requests are passed along a chain of potential handlers until one of them deals with the request.

        2. Command Pattern: The Command Design Pattern turns a request into a stand-alone object containing all the requested information. This transformation allows command execution to be parameterized with different requests, queues, or log operations and supports undoable operations. For example, GUI buttons. Each button has a command associated with it. When the button is pressed, its command is executed. 

        3. Interpreter Pattern: The Interpreter Design Pattern is used to design a component that interprets programs written in a dedicated language. It is used in C# when a system requires an automated and flexible way to include scripting capabilities.

        4. Iterator Pattern: The Iterator Design Pattern provides a way to access the elements of an aggregate object sequentially without exposing its underlying representation. In C#, it’s integral to the collection framework and is used extensively for safely navigating collections.

        5. Mediator Pattern: The Mediator Design Pattern reduces the dependencies between objects by making them communicate indirectly through a specially designed mediator object. This pattern is used in C# to facilitate better handling of complex communications that are hard to manage through direct comms. For example, chat rooms where users send messages to the mediator (chat room) rather than sending them directly to other users. The mediator then forwards the message to all other users.

        6. Memento Pattern: The Memento Design Pattern captures and externalizes an object’s internal state so that it can be restored later, all without violating encapsulation. This is useful in C# for implementing undo capabilities in software.

        7. Observer Pattern: The Observer Design Pattern allows several observer objects to see an event and respond to it. It is commonly used in C# to implement distributed event-handling systems. For example, an event-driven system like a stock market feed, where stocks update subscribed investors whenever their prices change.

        8. State Pattern: The State Design Pattern allows an object to alter its behavior when its internal state changes. This pattern is used in C# to manage the state in complex control flows. For example, a context-aware chatbot that changes its behavior based on the user’s status (e.g., new user, returning user, premium user). Each state would encapsulate the behavior and responses relevant to that particular user state.

        9. Strategy Pattern: The Strategy Design Pattern defines a family of algorithms, encapsulates each one, and makes them interchangeable. Strategy lets the algorithm vary independently from the clients that use it. In C#, it encapsulates algorithms as objects and makes them interchangeable. For example, a payment gateway system that supports multiple payment methods, like credit cards, PayPal, or cryptocurrency, can use the strategy pattern to encapsulate each payment method behind a common interface, making adding or removing payment methods easy.

        10. Template Method Pattern: The Template Method Design Pattern defines the skeleton of an algorithm in the superclass but lets subclasses override specific steps of the algorithm without changing its structure. This is used in C# to define a general workflow in a base class and allow subclasses to implement specific behavior.

        11. Visitor Pattern: The Visitor Design Pattern lets you define a new operation without changing the classes of the elements on which it operates. It is useful in C#, especially for operations applied to a group of objects with differing classes.

## Creational Design Pattern
1. Creational Design Pattern in C#

2. Factory Design Pattern in C#
2. Real-Time Examples of Factory Design Pattern in C#
    1. Payment Gateway Integration
    2. Document Conversion System
    2. Logging System
    2. A Simple System to Handle Notifications
    2. Discounts in an E-commerce Application
    2. Transport Application
    2. Developing a Graphics Editor
    2. Designing a System for a Bank
    2. Report Generation
    2. Cloud Storage System
    2. UI Theme System

3. Factory Method Design Pattern in C#
3. Real-Time Examples of Factory Method Design Pattern in C#
   1. Notification System
   2. Document Format Converters
   2. Report Generators
   2. Payment Gateway Integration
   2. Logistics Application

4. Abstract Factory Design Pattern in C#
4. Real-Time Examples of Abstract Factory Design Pattern in C#
   1. Payment Gateways in E-commerce
   2. Cross-Platform UI Development
   2. Vehicle Manufacturing Company
   2. Cross-Platform Application Configuration
   2. Furniture Shop
   2. Managing Connections to Different Types of Databases
   2. Multi-Device User Interfaces
   2. Animal Kingdoms
   2. Multimedia Software
   2. Beverages

5. Builder Design Pattern in C#
5. Real-Time Examples of the Builder Design Pattern in C#
   1. Building a Complex Computer System
   2. Building a Software for a Restaurant
   2. Creating Complex Profile Objects for a User Registration System
   2. Travel Agency where Users can Customize Holiday Packages
   2. Creating a Configuration for a Server Deployment
   2. StringBuilder
   2. HttpRequestMessage

6. Fluent Interface Design Pattern in C#
6. Real-Time Examples of Fluent Interface Design Pattern in C#
   1. Automapper Implementation using Fluent Interface
   2. FluentValidation
   2. RestSharp for API Requests
   2. Fluent SQL Query Builder
   2. Fluent HTML Tag Builder
   2. Fluent Shopping Cart Builder
   2. Fluent User Profile Builder
   2. Fluent Game Character Builder
   2. Fluent Pizza Builder
   2. Entity Framework Code First Model Properties Configuration
   2. Fluent Email Builder

7. Prototype Design Pattern in C#
7. Shallow Copy and Deep Copy in C#
7. Real-Time Examples of Prototype Design Pattern in C#
    1. Car Configurator Application
    2. Design Firm that deals with Floor Plans of Buildings
    2. Document Versioning System
    2. Software Application for an Event Management Company
    2. Building a User-Customizable GUI System
    2. Graphics Editors
    2. Database Record Duplication
    2. Game Development
    2. Configuration Templates
    2. Historical States for Undo Actions

8. Singleton Design Pattern in C#
8. Why Singleton Class is Sealed in C#
    - Sealing a class means it cannot be inherited by other classes, making it impossible for anyone to create a subclass and potentially introduce multiple instances of the Singleton.

8. Thread-Safe Singleton Design Pattern in C#
8. Lazy Loading vs Eager Loading in Singleton Design Pattern
8. Singleton VS Static Class in C#
    - Memory for static classes is allocated once in the high-frequency heap (a special heap for static data). They live throughout the application life cycle and are only cleaned up when the application domain unloads, or the application exits.

    - Memory for a singleton instance is allocated on the heap when the instance is created, usually the first time it is requested.

    - When to use Singleton vs Static class?
        - The choice between using a Singleton or a static class in C# depends on the specific requirements of your application. 
        - A Singleton is more appropriate if you need object-oriented features such as inheritance, interface implementation, and state management. 
        - A static class is simpler and more efficient if you need a container for stateless functions or static data that is accessed globally.
 
8. Singleton Design Pattern Real-Time Example Logging in C#
8. Singleton Design Pattern Real-Time Example Caching in C#
8. Real-Time Examples of Singleton Design Pattern in C#
    1. Service Proxies
    2. Database Connection Management
    2. Load Balancers
    2. Application Configuration Management
    2. User Session Management
    2. Application’s Theme Manager
    2. System Information Gatherer
    2. Notification Manager
    2. Task Scheduler
    2. Service Locator
    2. Data Sharing
    2. Application Counter Manager

## Structural Design Pattern
1. Structural Design Pattern in C#

2. Adapter Design Pattern in C#
2. Adapter Design Pattern Real-time Example
    1. Language Translator

3. Facade Design Pattern in C#
3. Facade Design Pattern Real-Time Example in C#

4. Decorator Design Pattern in C#
4. Decorator Design Pattern Real-Time Example
    1. Pizza

5. Bridge Design Pattern in C#
5. Bridge Design Pattern Real-Time Example
    1. Send Message
    
6. Composite Design Pattern in C#
6. Real-Time Example of Composite Design Pattern in C#
6. Composite Design Pattern Real-Time Example

7. Flyweight Design Pattern in C#
7. Real-Time Examples of Flyweight Design Patterns in C#
    1. Forest Simulation
    2. Coffee Shop that Offers Various Flavors of Coffee
    2. 2D Computer-Aided Design (CAD) System
    2. Vehicle License Plate Management System
    2. A Text Editor

8. Proxy Design Pattern in C#
8. Real-Time Examples of **Virtual Proxy** Design Pattern in C#
8. Real-Time Examples of **Remote Proxy** Design Pattern in C#
    1. When to use Remote Proxy Design Pattern in C#
        1. Distributed Systems
            - Network Communication: When objects need to communicate over a network, you want to abstract away the network communication details, like handling TCP/UDP connections, HTTP requests, or data serialization.
            - Resource Intensive Operations: If the client-side application can’t afford the resources (memory, CPU) needed to handle certain objects, a proxy residing closer to the resource can be beneficial.

        2. Access Control:
            - Authentication and Authorization: If certain objects should only be accessed with the proper permissions, a proxy can manage authentication and authorization checks before forwarding requests.

        3. Logging and Audit
            - Request Logging: When you want to keep a log of all interactions with an object, a proxy allows you to add logging mechanisms without modifying the actual object’s code.
            - Usage Metrics: If you need to monitor or gather usage metrics, a proxy can record and report usage details like which methods are being called, by whom, and how often.

        4. Caching
            - Response Caching: If repeated calls to certain methods are expensive in terms of time or resources and if the responses don’t change often, a proxy can cache responses and serve subsequent requests from the cache.

        5. Lazy Initialization
            - Resource Optimization: When an object is expensive to create and isn’t always needed, a proxy can manage the instantiation of that object and create it only when it’s needed.

        6. Interface Compatibility
            - Adaptation: When an object’s interface doesn’t align with the client’s expectations or needs, a proxy can translate or adapt the interface to something the client can work with.

        7. Life-cycle Management
            - Reference Counting: A proxy can keep track of the number of references to an object and manage the object’s life cycle, potentially deallocating it when it’s no longer needed.

        8. Real-Time Interaction
            - Asynchronous Operation: When working with asynchronous operations, a proxy can manage the operation (like sending requests, handling responses, etc.) while the client continues its work without waiting.

8. Real-Time Examples of **Cache Proxy** Design Pattern in C#
    1. When to use Cache Proxy Design Pattern in C#?
        1. Expensive Operations
        2. Rate-limited Services
        3. Reducing Network Latency
        4. Cost Efficiency
        5. Bandwidth Conservation
        6. Enhancing Availability
        7. Temporary Data Storage

8. Real-Time Examples of **Logging Proxy** Design Pattern in C#
    1. When to use Logging Proxy Design Pattern in C#?
        1. Audit and Compliance
        2. Troubleshooting and Debugging
        3. Performance Monitoring
        4. Third-party Libraries
        5. Decoupling Logging Logic
        6. Flexible Logging Levels
        7. Consistency Across Operations

8. Real-Time Examples of **Synchronization Proxy** Design Pattern in C#
    1. When to use Synchronization Proxy Design Pattern in C#?
        1. Shared Resources
        2. Thread Safety
        3. Managing Access Order
        4. Lazy Initialization
        5. Resource Pooling
        6. Additional Logging or Monitoring

8. Real-Time Examples of Firewall Proxy Design Pattern in C#
8. Real-Time Examples of Smart Reference Proxy Design Pattern in C#

## Behavioral Design Pattern
1. Behavioral Design Pattern in C#

2. Iterator Design Pattern in C#
    - IEnumerable, IEnumerator

2. Real-Time Examples of **Iterator** Design Pattern in C#
    1. Browsing Music Playlist
    2. Bookshelf
    2. Radio Station
    2. Navigating a Collection of TV Channels
    2. University Course Registration System
    2. Social Media Feed
    2. Restaurant Menu

3. Observer Design Pattern in C#
3. Real-Time Examples of **Observer** Design Pattern in C#
    1. JOB Portal System
    2. Server Monitoring System
    2. Weather Monitoring System
    2. Social Media Notification System
    2. Stock Market Tracking System
    2. E-Commerce System for Product Price Updates
    2. A News Publishing System

4. Chain of Responsibility Design Pattern in C#
4. Real-Time Examples of **Chain of Responsibility** Design Pattern
    1. Order Processing in an E-Commerce System
    2. Handling Document Approval in an Organization
    2. Handling User Support Queries
    2. Form Input Validation in a Web Application
    2. Logging System

5. State Design Pattern in C#
5. Real-Time Examples of **State** Design Pattern in C#
    1. Order Processing System
    2. Mobile Phone Ringer
    2. ATM Machine
    2. Traffic Light System
    2. Document Management
    2. Audio Player Context
    2. Product Lifecycle in an E-commerce Platform
    
6. Template Method Design Pattern in C#
6. Real-Time Examples of **Template** Method Design Pattern in C#
    1. Data Synchronization Between Source and Destination
    2. Online Shopping System
    2. Document Converter Tool
    2. Test-Taking Platforms (Online Exam)
    2. Online Food Recipes
    2. Fitness Workouts
    2. CI/CD Pipeline Execution
    2. Bank Account Operations
    2. Planning a Trip

7. Command Design Pattern in C#
7. Real-Time Examples of **Command** Design Pattern in C#
    1. Remote Control for a Television
    2. Restaurant Order System
    2. Smart Home System
    2. Simple Graphics Editor
    2. Banking System
    2. Text Editor
    2. Music Player Application
    2. E-Commerce Shopping Cart System

8. Visitor Design Pattern in C#
8. Real-Time Examples of **Visitor** Design Pattern in C#
    1. Computer Parts Store
    2. Postal Service System
    2. Online Shopping System
    2. Zoo Simulation
    2. Computer System Component Hierarchy
    2. Tax Calculation System
    2. Ticket Pricing System
    2. Post and Package Delivery System

9. Strategy Design Pattern in C#
9. Strategy Design Pattern Real-Time Examples – Travel and Payment
9. Real-Time Examples of **Strategy** Design Pattern in C#
    1. Image Processing Filters
    2. Payment Methods
    2. Tax Calculation System
    2. Shipping Cost Calculation
    2. Traffic Navigation System
    2. Document Rendering System
    2. Image Compression
    2. Discount Systems in an E-commerce Application
    2. Text Filtering in a Chat Application
    2. Document Serialization

10. Interpreter Design Pattern in C#
10. Real-Time Examples of **Interpreter** Design Pattern in C#
    1. Evaluate Permissions Based on a Simple Rule-Based Language
    2. Evaluating Mathematical Expressions
    2. Roman Numeral Interpreter
    2. Simple Markup Language
    2. Query Language for Filtering a Collection of Products
    2. Text-Based Role-Playing Game (RPG)

11. Mediator Design Pattern in C#
11. Real-Time Examples of **Mediator** Design Pattern in C#
    1. Air Traffic Control
    2. Chat Room
    3. Smart Home System
    4. UI Framework
    5. Taxi Dispatch System
    6. Stock Exchange
    7. Online Auction System
    8. Job Portal
    
12. Memento Design Pattern in C#
12. Real-Time Examples of **Memento** Design Patterns in C#
    1. Content Management System (CMS)
    2. Settings in a Software Application
    2. Banking System
    2. Game Character’s State Management
    2. Drawing Board
    2. Text Editors
    2. Shopping Cart System
    2. Game Save Mechanism
    2. Graphic Design Tool
    2. Thermostat Temperature Control

## Dependency Injection Design Pattern
1. Dependency Injection Design Pattern in C#
    - **Dependency Injection (DI)** is a design pattern used to implement **IoC (Inversion of Control)**.

2. Property and Method Dependency Injection in C#
3. Dependency Injection using Unity Container in MVC

## Repository Design Pattern
1. Repository Design Pattern in C#
    1. When to Use Repository Design Pattern in C#?
        1. Large and Complex Applications
        2. Applications Requiring High Testability
        3. When Working with Multiple Data Sources
        4. Decoupling Business Logic from Data Access
        5. When Data Access Logic Needs to be Reused
        6. Need for a Clean Architecture

    2. When NOT to Use Repository Design Pattern in C#?
        1. Simple CRUD Applications
        2. Applications with Highly Specific Data Access Needs
        3. Small-Scale Projects

2. Generic Repository Pattern in C#
3. Using Both Generic and Non-Generic Repository Pattern in C#
4. Unit Of Work in Repository Pattern

## Inversion Of Control
1. Inversion of Control in C#
2. Inversion of Control Using Factory Pattern in C#
3. Inversion of Control Using Dependency Inversion Principle
4. Inversion of Control Using Dependency Injection Pattern
5. Inversion of Control Containers in C#