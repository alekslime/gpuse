document.addEventListener('DOMContentLoaded', async () => {
  const form = document.querySelector('form.auth-panel');
  const emailInput = document.getElementById('email');
  const passwordInput = document.getElementById('password');
  const submitBtn = form.querySelector('button[type="submit"]');

  // 1. Already logged in? Go straight to browse.
  const me = await fetch('/api/me');
  if (me.ok) {
    window.location.href = 'browse.html';
    return;
  }

  // 2. Error message box, placed above the submit button
  const errorMsg = document.createElement('p');
  errorMsg.style.cssText = 'color:#ef4444;font-size:14px;margin:10px 0;display:none;';
  form.insertBefore(errorMsg, submitBtn);

  function showError(msg) {
    errorMsg.textContent = msg;
    errorMsg.style.display = 'block';
  }

  // 3. Submit -> POST /api/auth/login
  form.addEventListener('submit', async (e) => {
    e.preventDefault();
    errorMsg.style.display = 'none';
    submitBtn.disabled = true;

    try {
      const res = await fetch('/api/auth/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          email: emailInput.value,
          password: passwordInput.value
        })
      });

      if (res.ok) {
        window.location.href = 'browse.html'; // the server set the login cookie
        return;
      }

      const data = await res.json().catch(() => ({}));
      showError(data.error || 'Login failed. Please try again.');
    } catch (err) {
      showError('Could not reach the server.');
    } finally {
      submitBtn.disabled = false;
    }
  });
});
