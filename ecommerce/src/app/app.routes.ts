import { Routes } from '@angular/router';
import { Login } from './pages/login/login';
import { Register } from './pages/register/register';
import { About } from './pages/about/about';
import { Products } from './pages/products/products';
import { Cart } from './pages/cart/cart';
import { Dashboard } from './pages/dashboard/dashboard';
import { Contact } from './pages/contact/contact';


export const routes: Routes = [
  { path: '', component: Register },
  { path: 'Login', component: Login },
  { path: 'About', component: About },
  { path: 'Product/:id', component: Products },
  { path: 'Cart', component: Cart },
  {path:'Dashboard',component:Dashboard},
  {path:'Contact',component:Contact}
];
