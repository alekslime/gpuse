## notes ne pergjithsi 

by joen ora 21:16 -> Adding packages Microsoft.EntityFrameworkCore.Sqlite --version 10.0.16 & Microsoft.EntityFrameWorkCore.Design same version
-> working on new folders Models, Data, Auth, Endpoints

Fixxing these bitches feat(auth): connect login and signup pages to the backend API
- login.js: log in through POST /api/auth/login instead of localStorage
- signup.js: was a copy of login.js; now creates accounts through POST /api/auth/signup
- add session.js: shared header showing @handle + Log out, based on GET /api/me
- load session.js on browse, create, my-jobs, host and list-gpu pages
- remove old localStorage header code from browse.js and my-jobs.js



