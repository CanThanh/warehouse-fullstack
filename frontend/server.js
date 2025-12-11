const express = require('express');
const path = require('path');
const app = express();
const port = 4200;

// Serve admin-portal at /admin/
app.use('/admin', express.static(path.join(__dirname, 'dist/apps/admin-portal/browser')));
app.get('/admin/{*splat}', (req, res) => {
    res.sendFile(path.join(__dirname, 'dist/apps/admin-portal/browser/index.html'));
});

// Serve warehouse-portal at /warehouse/
app.use('/warehouse', express.static(path.join(__dirname, 'dist/apps/warehouse-portal/browser')));
app.get('/warehouse/{*splat}', (req, res) => {
    res.sendFile(path.join(__dirname, 'dist/apps/warehouse-portal/browser/index.html'));
});

// Redirect root to /admin/
app.get('/', (req, res) => {
    res.redirect('/admin/');
});

// Login routes - redirect to /admin/login
app.get('/login', (req, res) => {
    res.redirect('/admin/login');
});

app.listen(port, () => {
    console.log(`Server running at http://localhost:${port}`);
    console.log(`Admin Portal: http://localhost:${port}/admin/`);
    console.log(`Warehouse Portal: http://localhost:${port}/warehouse/`);
});

