# Copilot Reflection: InventoryHub

## Activity 1: Generate and refine integration code
Microsoft Copilot helped draft the two-project architecture, REST endpoints, Blazor HttpClient service, and UI components. I should review these suggestions and adapt them to my course work.

## Activity 2: Debug integration issues
Copilot reviewed likely failure points, including wrong API ports, CORS mismatches, null JSON responses, failed requests, and stale asynchronous responses. Error messages and cancellation logic were included. **This is a code review, not a claim that the application was run and debugged successfully.**

## Activity 3: Create and manage JSON
Copilot drafted typed product and paginated-response models, JSON request/response examples, and server-side validation. The Blazor client uses System.Net.Http.Json helpers.

## Activity 4: Optimize performance
Copilot added server-side filtering, bounded page sizes, pagination, asynchronous API calls, and cancellation of outdated GET requests to avoid unnecessary UI updates.

## Personal verification to complete
Run and test the app, document any actual bugs you encounter and how you fixed them, and revise this reflection in your own words before submitting. Do not claim test results you have not observed.
