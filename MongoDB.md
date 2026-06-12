# MongoDB

## What is MongoDB?

- MongoDB is an open-source NoSQL database. It is generally designed to store and manage large amounts of data efficiently. It was developed by MongoDB.Inc under Server-Side Public License (SSPL). It was initially released in 2009 and written in C++.

## How does data store in MongoDB?

- data is stored in **documents**, and **documents** are grouped in **collections**, and **collections** are stored in the **database**.

- MongoDB structure is based on the client-server model where the server accepts connections from the clients and perform actions on the database and a server is continuously running to connect the client and database.

1. **Database**: MongoDB Database is used to store collections and documents. A single database can hold multiple collections and documents.

2. **Collection**: In MongoDB, a collection is a group of documents. A single collection is schema-less and can contain multiple documents.

3. **Document**: In MongoDB, documents are used to store all the data in the form of fields and fields are key-value pairs. It has a dynamic schema which means that it is not necessary that all the documents present in the collection have the same set of fields or structures. MongoDB uses the BSON (Binary JSON) format to store data.

## Features of MongoDB

1. **Indexing**: the major concern of every database.
    - Indexing each and every document properly helps the database to improve search speed and performance.

2. **Sharding**: an important feature of MongoDB.
    - a process in which a large amount of dataset is split into several distributed instances.

3. **Schema-less database**: an important feature of MongoDB.
    - Schema-less database means a single collection can contain multiple documents and these documents can contain multiple fields, data, etc.
    - Due to this feature, MongoDB provides excellent flexibility to the database.

4. **Replication**:
    - When the data is stored on a single server then there are lots of possibilities or points where the failure occurs like server crash, old hardware failure, service interruption, etc. So, to overcome such problems MongoDB introduced replication.
    - In this process, multiple copies or replica sets of data are created on the physically isolated servers to increase the data availability and durability,

5. **Document-Oriented Model**:
    - MongoDB is purely a document-oriented database which means the data is stored in the documents, not in tables and the documents are further grouped in the collection.

6. High performance:

7. Load balancing: the main feature on which every database company works.
    - Fortunately, MongoDB supports replication, sharing, etc. due to which it can easily manage the large-scale load balancing.

8. Authentication: Security is the main feature of MongoDB so that only authorized users can access the database.
    - It provides various authentication mechanisms for its users.
    - The commonly used authentication is SCRAM (Salted Challenge Response Authentication).

9. Ad-Hoc Queries: MongoDB provides good support to ad-hoc queries due to which we can easily access the specific field or document from the database.

## Where do we use MongoDB?

1. Big data
2. Data hub
3. Managing user data and content
4. Developing mobile and social infrastructure
5. Real-Time Data Integration

## Advantages of MongoDB

- MongoDB provides a fully cloud-based application data platform.
- It provides flexible document schemas.
- It provides code native access.
- It provides more powerful queries and analytics.
- It has high performance.
- It can be easily installed in your system.
- It is cost-effective.

## Disadvantages of MongoDB

- It supports limited nesting which means you are not allowed to nest more than 100 documents.
- It has a limited data size which means the maximum size of the document is 16 MB.
- It uses high memory.
- It does not support joins.