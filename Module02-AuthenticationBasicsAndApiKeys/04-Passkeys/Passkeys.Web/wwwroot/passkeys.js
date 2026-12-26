const post = (url, body) => fetch(url, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: body && JSON.stringify(body)
});

// 4- Register in the browser: the device creates a key pair and asks for a fingerprint, a face or a PIN.
export async function register(email) {
    const response = await post(`/passkeys/register/options?email=${encodeURIComponent(email)}`);
    if (!response.ok) return 'This email is already registered.';

    const options = PublicKeyCredential.parseCreationOptionsFromJSON(await response.json());
    const credential = await navigator.credentials.create({ publicKey: options });
    return (await post('/passkeys/register', credential)).text();
}

// 7- Log in: the device signs the challenge with the private key. The key never leaves the device.
export async function login() {
    const response = await post('/passkeys/login/options');
    const options = PublicKeyCredential.parseRequestOptionsFromJSON(await response.json());
    const credential = await navigator.credentials.get({ publicKey: options });
    const result = await post('/passkeys/login', credential);
    return result.ok ? (await fetch('/me')).text() : 'Login failed.';
}
