import { PageModule } from '@abp/ng.components/page';
import { CoreModule, ListService, PagedResultDto } from '@abp/ng.core';
import { ThemeSharedModule } from '@abp/ng.theme.shared';
import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CategoryService } from 'src/app/proxy/categories/category.service';
import { CategoryDto } from 'src/app/proxy/categories/models';

@Component({
  selector: 'app-category',
  standalone: true,
  imports: [CommonModule, ThemeSharedModule, ReactiveFormsModule,CoreModule, PageModule],
  providers: [ListService],
  templateUrl: './category.html',
  styleUrl: './category.scss'
})
export class Category {
  public readonly list = inject(ListService);
  private readonly categoryService = inject(CategoryService);
  private readonly fb = inject(FormBuilder);

  // Quản lý dữ liệu bằng Signal
  categories = signal<PagedResultDto<CategoryDto>>({ items: [], totalCount: 0 });
  
  // Logic cho Modal Form
  isModalOpen = false;
  form = this.fb.group({
    name: ['', [Validators.required]],
    description: [''],
    imageUrl: ['']
  });
  selectedId: string | null = null;

  constructor() {
    // Kết nối ListService với hàm getList từ proxy
    const streamCreator = (query) => this.categoryService.getList(query);
    this.list.hookToQuery(streamCreator).subscribe(response => {
      this.categories.set(response);
    });
  }

  create() {
    this.selectedId = null;
    this.form.reset();
    this.isModalOpen = true;
  }

  edit(id: string) {
    this.categoryService.get(id).subscribe((category) => {
      this.selectedId = id;
      this.form.patchValue(category);
      this.isModalOpen = true;
    });
  }

  save() {
    if (this.form.invalid) return;

    const request = this.selectedId
      ? this.categoryService.update(this.selectedId, this.form.value as any)
      : this.categoryService.create(this.form.value as any);

    request.subscribe(() => {
      this.isModalOpen = false;
      this.list.get(); // Refresh danh sách
    });
  }

  delete(id: string) {
    // Tích hợp sẵn Confirmation của ABP
    this.categoryService.delete(id).subscribe(() => this.list.get());
  }

  // Thêm getter để lấy giá trị imageUrl hiện tại từ form
get currentImageUrl(): string {
  return this.form.get('imageUrl')?.value || '';
}
}
