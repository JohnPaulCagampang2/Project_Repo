<!DOCTYPE html>
<html>
<head>
    <title>Dashboard</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body class="bg-light d-flex justify-content-center align-items-center vh-100">
    <div class="text-center">
        <h1>Welcome, {{ auth()->user()->name }} 🎉</h1>
        <a href="/logout" class="btn btn-danger mt-3">Logout</a>
    </div>
</body>
</html>