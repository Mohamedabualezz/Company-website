import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { clientAuthGuard, clientLoginGuard } from './core/guards/client-auth.guard';
import { pageVisibilityGuard } from './core/guards/page-visibility.guard';
import { HomeComponent } from './features/public/home/home.component';

export const routes: Routes = [
  // --- Public Website Routes ---
  {
    path: '',
    component: HomeComponent,
    title: 'INVOX – Custom Software Solutions for Your Business Growth'
  },
  {
    path: 'services',
    canActivate: [pageVisibilityGuard('services')],
    loadComponent: () => import('./features/public/services/services.component').then(m => m.ServicesComponent),
    title: 'Services – INVOX'
  },
  {
    path: 'projects',
    canActivate: [pageVisibilityGuard('projects')],
    loadComponent: () => import('./features/public/projects/projects.component').then(m => m.ProjectsComponent),
    title: 'Projects & Case Studies – INVOX'
  },
  {
    path: 'projects/:slug',
    canActivate: [pageVisibilityGuard('projects')],
    loadComponent: () => import('./features/public/projects/project-detail/project-detail.component').then(m => m.ProjectDetailComponent),
    title: 'Technical Case Study – INVOX'
  },
  {
    path: 'clients',
    canActivate: [pageVisibilityGuard('clients')],
    loadComponent: () => import('./features/public/clients/our-clients.component').then(m => m.OurClientsComponent),
    title: 'Our Clients – INVOX'
  },
  {
    path: 'founders',
    canActivate: [pageVisibilityGuard('founders')],
    loadComponent: () => import('./features/public/founders/founders.component').then(m => m.FoundersComponent),
    title: 'Founders – INVOX'
  },
  {
    path: 'contact',
    canActivate: [pageVisibilityGuard('contact')],
    loadComponent: () => import('./features/public/contact/contact.component').then(m => m.ContactComponent),
    title: 'Contact Engineering – INVOX'
  },
  {
    path: 'start-project',
    loadComponent: () => import('./features/public/project-builder/project-builder.component').then(m => m.ProjectBuilderComponent),
    title: 'Start a Project – INVOX'
  },

  // --- Client Portal & Authentication ---
  {
    path: 'portal/login',
    canActivate: [clientLoginGuard],
    data: { mode: 'login' },
    loadComponent: () => import('./features/client/auth/client-auth.component').then(m => m.ClientAuthComponent),
    title: 'Login – INVOX'
  },
  {
    path: 'portal/register',
    canActivate: [clientLoginGuard],
    data: { mode: 'register' },
    loadComponent: () => import('./features/client/auth/client-auth.component').then(m => m.ClientAuthComponent),
    title: 'Create Client Account – INVOX'
  },
  {
    path: 'portal/forgot-password',
    loadComponent: () => import('./features/client/forgot-password/forgot-password.component').then(m => m.ForgotPasswordComponent),
    title: 'Reset Password – INVOX'
  },
  {
    path: 'portal',
    canActivate: [clientAuthGuard],
    loadComponent: () => import('./features/client/portal/client-portal.component').then(m => m.ClientPortalComponent),
    title: 'My Projects Portal – INVOX'
  },

  // --- Legacy Admin Login Redirect (Unified Login lives at /portal/login) ---
  {
    path: 'admin/login',
    redirectTo: 'portal/login',
    pathMatch: 'full'
  },
  {
    path: 'admin/change-password',
    redirectTo: 'admin/settings',
    pathMatch: 'full'
  },

  // --- Protected Founder Admin Dashboard ---
  {
    path: 'admin',
    canActivate: [authGuard],
    loadComponent: () => import('./features/admin/layout/admin-layout.component').then(m => m.AdminLayoutComponent),
    children: [
      {
        path: '',
        loadComponent: () => import('./features/admin/overview/overview.component').then(m => m.OverviewComponent),
        title: 'Executive Overview – INVOX Founder Admin'
      },
      {
        path: 'project-requests',
        loadComponent: () => import('./features/admin/project-requests/project-requests.component').then(m => m.ProjectRequestsComponent),
        title: 'Project Requests – INVOX Founder Admin'
      },
      {
        path: 'project-requests/:id',
        loadComponent: () => import('./features/admin/project-requests/project-request-detail/project-request-detail.component').then(m => m.ProjectRequestDetailComponent),
        title: 'Project Request Inspection – INVOX Founder Admin'
      },
      {
        path: 'clients',
        loadComponent: () => import('./features/admin/clients/clients.component').then(m => m.ClientsComponent),
        title: 'Client Management – INVOX Founder Admin'
      },
      {
        path: 'clients/:id',
        loadComponent: () => import('./features/admin/clients/client-detail/client-detail.component').then(m => m.ClientDetailComponent),
        title: 'Client Profile & History – INVOX Founder Admin'
      },
      {
        path: 'contact-messages',
        loadComponent: () => import('./features/admin/contact-messages/contact-messages.component').then(m => m.ContactMessagesComponent),
        title: 'Contact Messages – INVOX Founder Admin'
      },
      {
        path: 'portfolio',
        loadComponent: () => import('./features/admin/portfolio/portfolio-admin.component').then(m => m.PortfolioAdminComponent),
        title: 'Portfolio Management – INVOX Founder Admin'
      },
      {
        path: 'our-clients',
        loadComponent: () => import('./features/admin/showcase-clients/admin-showcase-clients.component').then(m => m.AdminShowcaseClientsComponent),
        title: 'Our Clients Showcase – INVOX Founder Admin'
      },
      {
        path: 'partners',
        loadComponent: () => import('./features/admin/partners/admin-partners.component').then(m => m.AdminPartnersComponent),
        title: 'Partners Management – INVOX Founder Admin'
      },
      {
        path: 'founders',
        loadComponent: () => import('./features/admin/founders/admin-founders.component').then(m => m.AdminFoundersComponent),
        title: 'Founders Management – INVOX Founder Admin'
      },
      {
        path: 'hero',
        loadComponent: () => import('./features/admin/hero-settings/admin-hero-settings.component').then(m => m.AdminHeroSettingsComponent),
        title: 'Hero Section Settings – INVOX Founder Admin'
      },
      {
        path: 'contact-info',
        loadComponent: () => import('./features/admin/contact-info/admin-contact-info.component').then(m => m.AdminContactInfoComponent),
        title: 'Contact Info & Links – INVOX Founder Admin'
      },
      {
        path: 'notifications',
        loadComponent: () => import('./features/admin/notifications/notifications.component').then(m => m.NotificationsComponent),
        title: 'Founder Notifications – INVOX Founder Admin'
      },
      {
        path: 'settings',
        loadComponent: () => import('./features/admin/account-settings/account-settings.component').then(m => m.AccountSettingsComponent),
        title: 'Account Settings – INVOX Founder Admin'
      },
      {
        path: 'profile',
        redirectTo: 'settings',
        pathMatch: 'full'
      }
    ]
  },

  // Wildcard Fallback
  {
    path: '**',
    redirectTo: ''
  }
];
