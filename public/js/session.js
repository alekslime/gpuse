// Shared by every page with a header: when someone is logged in, shows
// "@handle  [Log out]" in place of the "Sign in" button (or next to the
// header's button on pages that have no "Sign in" button).
// Other scripts can use window.gpuseUser (null when logged out).
window.gpuseUser = null;

window.gpuseUserReady = (async () => {
  try {
    const res = await fetch('/api/me');
    if (res.ok) {
      window.gpuseUser = await res.json();
    }
  } catch (err) {
    // server down -> treat as logged out
  }
  return window.gpuseUser;
})();

document.addEventListener('DOMContentLoaded', async () => {
  const user = await window.gpuseUserReady;
  const header = document.querySelector('header.nav');
  if (!user || !header) return;

  const box = document.createElement('div');
  box.style.cssText = 'display:flex;align-items:center;gap:10px;';

  const name = document.createElement('span');
  name.style.cssText = 'font-size:14px;font-weight:600;color:#fff;';
  name.textContent = user.handle; // textContent, not innerHTML: a handle is user input

  const logoutBtn = document.createElement('button');
  logoutBtn.className = 'btn';
  logoutBtn.style.cssText = 'cursor:pointer;padding:6px 12px;font-size:13px;';
  logoutBtn.textContent = 'Log out';
  logoutBtn.addEventListener('click', async () => {
    await fetch('/api/auth/logout', { method: 'POST' });
    window.location.href = 'index.html';
  });

  box.append(name, logoutBtn);

  const signInBtn = header.querySelector('a[href="login.html"]');
  if (signInBtn) {
    signInBtn.replaceWith(box);
  } else {
    header.appendChild(box);
  }
});
