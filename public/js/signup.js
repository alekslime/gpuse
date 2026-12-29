document.addEventListener('DOMContentLoaded', async () => {
  const form = document.querySelector('form.auth-panel');
  const handleInput = document.getElementById('handle');
  const emailInput = document.getElementById('email');
  const passwordInput = document.getElementById('password');
  const confirmInput = document.getElementById('confirm');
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

  // 3. Submit -> POST /api/auth/signup
  form.addEventListener('submit', async (e) => {
    e.preventDefault();
    errorMsg.style.display = 'none';

    // quick checks in the browser; the server checks everything again
    if (passwordInput.value.length < 8) {
      showError('Password must be at least 8 characters.');
      return;
    }
    if (passwordInput.value !== confirmInput.value) {
      showError('Passwords do not match.');
      return;
    }

    submitBtn.disabled = true;
    try {
      const res = await fetch('/api/auth/signup', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          handle: handleInput.value,
          email: emailInput.value,
          password: passwordInput.value
        })
      });

      if (res.ok) {
        window.location.href = 'browse.html'; // signup also logs you in
        return;
      }

      const data = await res.json().catch(() => ({}));
      showError(data.error || 'Sign up failed. Please try again.');
    } catch (err) {
      showError('Could not reach the server.');
    } finally {
      submitBtn.disabled = false;
    }
  });
});
