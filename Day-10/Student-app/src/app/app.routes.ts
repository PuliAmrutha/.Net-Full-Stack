import { Header } from './header/header';
import { Routes } from '@angular/router';
import { StudentCard } from './student-card/student-card';
import { Footer } from './footer/footer';
import { Home } from './home/home';

export const routes: Routes = [
  {path:"studentcard/:id",component:StudentCard},
  {path:"footer",component:Footer},
  {path:"header",component:Header},
  {path:"home",component:Home}
];
