import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
//import { LoginComponent } from './auth/login/login';
//import { SignupComponent } from './auth/signup/signup';
import { LayoutComponent } from './layout/layout';
import { DashboardComponent } from './dashboard/dashboard';
import { WatchlistComponent } from './watchlist/watchlist';
import { authGuard } from './guards/auth-guard';
import { LandingComponent } from './landing/landing'; // <-- Make sure this is imported

const routes: Routes = [
  // Authentication routes still exist outside the main layout
  //{ path: 'login', component: LoginComponent },
  //{ path: 'signup', component: SignupComponent },

  // The LayoutComponent now wraps the root path and its children
  {
    path: '',
    component: LayoutComponent, // The navbar is in here
    children: [
      // The Landing Page is now a child of the Layout, so it gets the navbar.
      // It does NOT have a canActivate guard, so it's public.

      // The protected pages are ALSO children, but they DO have the guard.
      { path: 'landing', component: LandingComponent },
      { path: 'dashboard', component: DashboardComponent, canActivate: [authGuard] },
      { path: 'watchlist', component: WatchlistComponent, canActivate: [authGuard] },

      // The old '/app' path is no longer needed, but we can keep it for redirects
      // This is now the default PROTECTED route.
      //{ path: 'app', redirectTo: 'dashboard', pathMatch: 'full' },

      // The default PUBLIC route for the entire application.
      { path: '', redirectTo: 'landing', pathMatch: 'full' }
    ]
  },
  { path: 'app', redirectTo: '/dashboard', pathMatch: 'full' },
  { path: 'app/dashboard', redirectTo: '/dashboard', pathMatch: 'full' },
  { path: 'app/watchlist', redirectTo: '/watchlist', pathMatch: 'full' },
  // A final catch-all to redirect any unknown URL to the landing page
  { path: '**', redirectTo: 'landing' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
