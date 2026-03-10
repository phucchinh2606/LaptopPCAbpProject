import { ConfigStateService, PermissionService, RoutesService, eLayoutType } from '@abp/ng.core';
import { inject, provideAppInitializer } from '@angular/core';

export const APP_ROUTE_PROVIDER = [
  provideAppInitializer(() => {
    configureRoutes();
  }),
];

function configureRoutes() {
  const routes = inject(RoutesService);
  routes.add([
    {
      path: '/home',
      name: '::Menu:Home',
      iconClass: 'fas fa-home',
      order: 1,
      layout: eLayoutType.application,
    },
    {
      path: '/admin/categories',
      name: '::Menu:Categories',
      iconClass: 'fas fa-list',
      order: 2,
      layout: eLayoutType.application,
      requiredPolicy: 'LaptopPC.Categories',
    },
    {
      path: '/admin/products',
      name: '::Menu:Products',
      iconClass: 'fas fa-laptop',
      order: 3,
      layout: eLayoutType.application,
      requiredPolicy: 'LaptopPC.Products',
    },
    {
      path: '/admin/orders',
      name: '::Menu:Orders',
      iconClass: 'fas fa-shopping-cart',
      order: 4,
      layout: eLayoutType.application,
      requiredPolicy: 'LaptopPC.Orders',
    },
  ]);
}
