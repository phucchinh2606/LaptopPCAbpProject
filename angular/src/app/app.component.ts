import { Component, inject, OnInit } from '@angular/core';
import { AuthService, ConfigStateService, DynamicLayoutComponent } from '@abp/ng.core';
import { LoaderBarComponent } from '@abp/ng.theme.shared';
import { Router } from '@angular/router';
import { filter, take } from 'rxjs';

@Component({
  selector: 'app-root',
  template: `
    <abp-loader-bar />
    <abp-dynamic-layout />
  `,
  imports: [LoaderBarComponent, DynamicLayoutComponent],
})

export class AppComponent implements OnInit {
  public readonly authService = inject(AuthService);
  private readonly configState = inject(ConfigStateService);
  private readonly router = inject(Router);

  // app.component.ts sửa lại ngOnInit
ngOnInit() {
  this.configState.getDeep$('auth.grantedPolicies').pipe(
    // Đợi đến khi giá trị policies không còn rỗng (ABP đã load xong quyền từ Server)
    filter(policies => !!policies && Object.keys(policies).length > 0),
    take(1)
  ).subscribe(() => {
    this.redirectBasedOnRole();
  });
}

  private redirectBasedOnRole() {
  const currentUser = this.configState.getDeep('currentUser');
  
  // Kiểm tra xem trong mảng roles có chữ 'admin' không
  const isAdminRole = currentUser?.roles?.includes('admin');

  if (isAdminRole) {
    this.router.navigate(['/home']);
  } else {
    this.router.navigate(['/']);
  }
}

}
