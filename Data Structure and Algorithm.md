# Data Structure and Algorithm (DSA)

# DSA – Introduction

## 1- Introduction to Data Structure
1. What is the data structure?
    - Data Structure is all about the arrangement of data and efficient operations on the data.
    - The term ‘data’, we use at many places like data structure, databases, data warehouse, big data, etc.

2. Where the data and program are kept? Main memory
    1. **CPU**: CPU stands for the **central processing unit**. This is going to be our microprocessor or Processor. CPU is the processor that will execute our programs i.e. it will execute the instructions.

    2. **Main Memory**: This is also called **RAM**. The **main memory** is **temporary memory** or we can say working memory (it is also called **primary memory**)

    2. **HDD Storage**: This is our **hard disk** or **external storage** or simply called Storage where the program files and data files are stored. This is also called **permanent memory**.

3. How we can organize the data inside the **main memory** so that it can be efficiently used by the application?
    - The arrangement or organizing of data inside the main memory for efficient utilization by the application. That arrangement of data is called a Data Structure. So, the data structure is formed in the main memory during the execution time of a program. When the program runs, it needs the data.

4. Databases?
    - When the data is larger in size or commercial data i.e. used in businesses like banks or retail stores or manufacturing firms, they will have a lot of data and they will have some organized data in the form of database tables or relational data and all those data is stored on the disk.

5. Data Warehouse
    - The commercial data i.e. the data used in businesses, will have a huge amount of data coming daily like many customers are making transactions or a lot of goods are manufactured and sold. So, the data size will be growing day by day. The large size data or very large data may not be used daily like 1-year old data or 10-year-old data that may not be used now.

    - The commercial data can be categorized into two that is **operational data** or **legacy data**
        - Operational data: The operational data that is used daily
        - Legacy data: Old data
            - the old data will help the organization in making decisions.
            - This large size data is a data warehouse and the algorithms written for analyzing those are called **data mining algorithms**.

6. Big Data
    - With the start of the internet, huge-sized data is accumulating day by day on the internet. That data is about things, about peoples, about places. a lot of data is available on the internet and by analyzing that data we can take a lot of decisions that is for management, governance, and for businesses. The analysis is very useful for that data. Storing and utilizing that very large-sized data and that study is Big Data.

7. Why Data Structure?
    - In computer science, a data structure is a data organization, management, and storage format that enables efficient access and modification. More precisely, a data structure is a collection of data values, the relationships among them, and the functions or operations that can be applied to the data.

## 2- Physical vs Logical Data Structure

Data Structures are categorized as **physical data structures** and **logical data structures**.

1. Physical Data Structure: **Array and LinkedList**
    - When to use the **array** data structure?
        - when we are sure what is the maximum number of elements that we are going to store.

2. Logical Data Structure: **Stack, Queue, Tree, Graph, Hash Table**
    - When to use the **Linked List** data structure?
        - when we are not sure what is the maximum number of elements that we are going to store.

    - Logical data structure: operation on Physical data structure/

    - Classification:
        - Linear Data Structure: **Stack, Queue**
        - Non-linear data structures: **Trees, Graphs**
            + The trees are a non-linear data structure and they will be organized in a hierarchy.
            + The graph is a collection of nodes and the links between the nodes.

    - linear or tabular data structure: **Hash Table**

## 3- Stack vs Heap Memory, code section
- Main Memory: Heap, Stack, Code Section

## 4- Abstract Data Type (ADT)
- A data type is defined as
    1. Representation of data and
    2. Operations on data

- What is Abstract? The abstract means hiding internal details.
- Abstract Data Type concept is related to Object-Oriented Programming languages. 
    - When the Object programming languages being started used in software Development then using the classes, we can define our own data types. 

- **Array** (data structure): One dimensional array, Two-dimensional array, Multi-dimensional array
- **Linked List** (data structure): Single, Double, Circular Linked List.

## 5- Time and Space Complexity
1. Time complexity:
    1. Array: O(n), O(n2), O(log2n)
    2. Metrix: O(n2)

## 6- What is Algorithm?

- An algorithm is a step-by-step procedure or formula to solve a problem.

- Algorithms Characteristics: 1- Input, 2- Output, 3- Precise steps, 4- Finite, 5- Uniqueness

- Properties of a good algorithm
    1. Input and output should be clearly defined.
    2. Each step in the algorithm should be clear and unambiguous.
    3. Algorithms should be most effective among many different ways to solve a problem.

## 7- Analysis of Algorithm
- Why Analysis of Algorithm?
    - Algorithm analysis helps to determine the best among others in terms of time and space consumed.
    - Example: 
        + Going from one place to another: Bus, Train, Flight, Car, etc. Select the best mode which is cost-efficient and time-consuming, depends on the situation.
        + In computer science to sort an array: insertion sort, selection sort, quick sort, merge sort, etc.

- How to compare Algorithms?
    - **Asymptotic Analysis** is a big idea that handles the above issues in analyzing algorithms.
        + evaluate the performance of an algorithm in terms of **input size**.
        
    - Does **Asymptotic Analysis** always work?
        - Asymptotic Analysis is not perfect, but that’s the best way available for analyzing algorithms.

- What is the Rate of Growth?
    + Commonly used rate of Growths
        ```
        Time Complexity | Name | Example

        1     | Constant | Adding an element to the front of a Linked List
        log n | Logarithmic | Finding an element in a sorted array
        n     | Linear | Finding an element in an unsorted array
        nlogn | Linear Logarithmic | Sorting n items by 'Divide and Conquer'
        n2    | Quadratic | Shortest path between two nodes in a graph
        n3    | Cubic | Matrix Multiplication
        2n    | Exponential | The Towers of H
        ```

    + Commonly used functions and Their comparison
        ```
        f(n) = 1: constant functions
        f(n) = n: Linear function
        f(n) = n2: Quadratic functions
        f(n) = n3: Cubic functions
        f(n) = log(n): logarithmic functions
        f(n) = nlog(n): superlinear functions
        f(n) = 2n: exponential functions
        f(n) = n!: factorial functions
        ```

- Types of Analysis
    - To analyze the given algorithm we need to know on what inputs the algorithm is taking less time (performing well) and on what inputs the algorithm is taking a huge time.

    1. **Worst Case**: Defines the input for which the algorithm takes a huge time. Input is the one for which the algorithm runs slower.
    2. **Best Case**: Defines the input for which algorithm takes the lowest time. Input is the one for which algorithm works fastest.
    3. **Average Case**: Provides a prediction about the running time of the algorithm. Assumes that the input is random.
    - Example:
        + f(n) = n2 + 500, for worst-case
        + f(n) = n + 100n + 500, for best case

## 8- Big-O Notation
1. What is Big-O Notation?
    - Algorithms have three pillars: Input, Output and process
    - Big-O Notation tells that if your input data increases, then how and in what rate, your algorithm processing time increases.

    - Example:
        ```
        5 records => 27 seconds, 10 records => 105 seconds, 50 records => 2550 seconds
        => Time ~= (Record)2 => O(Rec2) => 0(n2)
        ```

    - Big-0 notations:
        - **O(1)**: Even if the number of records or input data increases, the processing time will be constant. When you see O(1), then you should not be a worry as it is a good algorithm.

        - **O(logn)**: From a practical point of view, definitely when the number of records increases, there will be a performance drop. If there is a performance drop, we will be happy to see O(logn).
            + O(1) and O(logn) are considered as good gone.

        - **O(n)**: When we see O(n), then we need to worry about the algorithm. When the number of data is increasing or the input is increasing, the processing time is also increasing linearly. It is considered an OK zone.

        - **O(2n)/O(n2)/O(nlogn)**: When you see expositional or quadratic, then it is considered to be a bad zone. Generally, we don’t want to see the performance of the algorithm in these zones.

## 9- Properties of Asymptotic Notations

## 10- Master Theorem
- The **master theorem** is used in calculating the time complexity of recurrence relations (**divide and conquer algorithms**) in a simple and quick way.

## 11- Recursion And BackTracking
1. What is Recursion?
    - Any function which calls itself is called recursive. A recursive method solves a problem by calling a copy of itself to work on a smaller problem. This is called the recursion step. The recursion step can result in many more such recursive calls.

2. Why Recursion?
3. Recursion and Memory (Visualization)
4. Recursion versus Iteration
    - which way is better? depends on what we are trying to do.
    - Recursion:
        - Terminates when a base case is reached.
        - Each recursive call requires extra space on the stack frame (memory).
        - If we get infinite recursion, the program may run out of memory and result in a stack overflow.
        - Solutions to some problems are easier to formulate recursively.
    - Iteration:
        - Terminates when a condition is proven to be false.
        - Each iteration does not require extra space.
        - An infinite loop could loop forever since there is no extra memory being created.
        - Iterative solutions to a problem may not always be as obvious as a recursive solution.

5. Example Algorithms of Recursion

6. What is Backtracking?
    - Backtracking is an improvement of the brute force approach. It searches for a solution to a problem among all available options.

# Recursion
# Array
# Matrices
# 2- Linked List Data Structure
# 3- Stack Data Structure
# 4- Queue Data Structure
# 5- Tree Data Structure
