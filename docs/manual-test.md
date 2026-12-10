# Create a post

ID: TC-01

Precondition: Postman or another API client, internet access.

| Step | Expected result |
|---|---|
| Send POST to https://jsonplaceholder.typicode.com/posts with the JSON below and Content-Type: application/json | Status 201 |
| Check the response body | userId, title and body match the request |
| Check the returned id | A positive integer is returned |

```json
{"userId": 1, "title": "New post", "body": "Test message"}
```

Status: Not run.

Other checks to try: empty title, missing userId, invalid JSON and long text. JSONPlaceholder is a mock API, so validation rules would need to be confirmed before reporting bugs.
