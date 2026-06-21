# Example Provider C#
This is an example of a micro-service that can act as a Provider. It's a backend for a forum where you can log in and create posts.

It relies on two other services: a database and an SSO. Neither of these need to actually run for you to perform CDCT. In fact, neither has not been implemented at all.

The frontend, which is the Consumer, has been implemented at https://github.com/PracticalPact/example-consumer-csharp.

## Run
Because the database and SSO do not exist, you can not just run this program normally. You can however run the Providers tests and verify a contract.

Start by exploring PostEndpoints.cs a bit to get an understanding of how this application works.

On the ```main``` branch you can find the full Provider test implementation in the ProviderTests project. You can read through that and run the tests with ```dotnet test```.

On the ```without-cdct``` branch all CDCT has been stripped. You can try to implement it yourself from that starting point.