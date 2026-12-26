const show = text => document.getElementById('result').textContent = text;

// 9- The browser code: relative addresses, our header, and no token anywhere.
const call = async url => {
    const response = await fetch(url, { headers: { 'X-CSRF': '1' } });
    return response.ok ? await response.json() : `HTTP ${response.status}`;
};

call('/bff/user').then(user => document.getElementById('user').textContent = `User: ${user.name ?? user}`);

document.getElementById('orders').onclick = async () => show(JSON.stringify(await call('/api/orders')));

document.getElementById('look').onclick = () => show(
    `document.cookie: ${document.cookie || '(empty)'}, localStorage entries: ${localStorage.length}`);
