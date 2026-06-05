import { Routes } from '@angular/router';
import { BrowsingComponent } from './pages/browsing/browsing.component';
import { EditComponent } from './pages/edit/edit.component';

export const routes: Routes = [
  { path: '', component: BrowsingComponent, title: 'Browse Games' },
  { path: 'edit', component: EditComponent, title: 'Add new Game' },
  { path: 'edit/:id', component: EditComponent, title: 'Edit Game' },
  { path: '**', redirectTo: '' }
];