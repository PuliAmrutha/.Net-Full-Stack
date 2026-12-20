import { Routes } from '@angular/router';
import { Home } from './home/home';
import { Shows } from './shows/shows';
import { ShowDetails } from './show-details/show-details';
import { Episodes } from './episodes/episodes';

export const routes: Routes = [
  {
    path: 'home',
    component: Home
  },
  {
    path: '',
    redirectTo: 'home',
    pathMatch: 'full'
  },
  {
    path: 'shows',
    component: Shows
  },
  {
    path: 'shows/:id',
    component: ShowDetails
  },
  {
    path: 'shows/:id/episodes',
    component: Episodes
  },
];
