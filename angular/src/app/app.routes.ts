import { authGuard, eLayoutType, permissionGuard } from '@abp/ng.core';
import { Routes } from '@angular/router';

export const APP_ROUTES: Routes = [
  {
    path: '',
    pathMatch: 'full',
    loadComponent: () => import('./customer/homepage/homepage').then(c => c.Homepage),
  },
  {
    path: 'home',
    pathMatch: 'full',
    loadComponent: () => import('./home/home.component').then(c => c.HomeComponent),
  },
  {
    path: 'account',
    loadChildren: () => import('@abp/ng.account').then(c => c.createRoutes()),
  },
  {
    path: 'identity',
    loadChildren: () => import('@abp/ng.identity').then(c => c.createRoutes()),
  },
  {
    path: 'tenant-management',
    loadChildren: () => import('@abp/ng.tenant-management').then(c => c.createRoutes()),
  },
  {
    path: 'setting-management',
    loadChildren: () => import('@abp/ng.setting-management').then(c => c.createRoutes()),
  },
  {
    path: 'admin/categories',
    loadComponent: () => import('./admin/category/category').then(m => m.Category),
  },
  {
    path: 'admin/products',
    loadComponent: () => import('./admin/product/product').then(m => m.Product),
  },
  {
    path: 'admin/orders',
    loadComponent: () => import('./admin/order/order').then(m => m.Order),
  },
  {
    path: 'products/:id',
    loadComponent: () =>
      import('./customer/product-detail/product-detail').then(c => c.ProductDetail),
  },
  {
    path: 'products',
    loadComponent: () => import('./customer/product-page/product-page').then(m => m.ProductPage),
  },
  {
    path: 'cart',
    loadComponent: () => import('./customer/cart-page/cart-page').then(m => m.CartPage),
  },
  {
    path: 'checkout',
    loadComponent: () => import('./customer/checkout-page/checkout-page').then(m => m.CheckoutPage),
  },
  {
    path: 'profile',
    loadComponent: () => import('./customer/profile-page/profile-page').then(m => m.ProfilePage),
  },
];
