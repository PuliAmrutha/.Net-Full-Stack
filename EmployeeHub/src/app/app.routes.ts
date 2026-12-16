import { Routes } from '@angular/router';
import { Login } from './login/login';
import { Register } from './register/register';
import { Dashboard } from './dashboard/dashboard';
import { Profile } from './dashboard/profile/profile';
import { userAuthGuard } from './guards/user-auth-guard';
import { Unauthorized } from './unauthorized/unauthorized';
import { NotFound } from './not-found/not-found';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: Login },
  { path: 'register', component: Register },
  {
    path: 'dashboard',
    children: [{ path: 'profile', component: Profile }],
    canActivate: [userAuthGuard],
    data: {
      role: ['employee', 'admin'],
    },
    component: Dashboard,
  },
  {path:"unauthorized",component:Unauthorized},
  {path:"**",component:NotFound}
];
