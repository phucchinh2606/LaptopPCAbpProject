import { PageModule } from '@abp/ng.components/page';
import { CoreModule, ListService, PagedResultDto } from '@abp/ng.core';
import { ThemeSharedModule } from '@abp/ng.theme.shared';
import { CommonModule } from '@angular/common';
import { Component, inject, OnDestroy, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { debounceTime, distinctUntilChanged, Subject, takeUntil } from 'rxjs';
import { CategoryService } from 'src/app/proxy/categories/category.service';
import { CategoryDto } from 'src/app/proxy/categories/models';
import { ProductDto } from 'src/app/proxy/products/models';
import { ProductService } from 'src/app/proxy/products/product.service';

@Component({
  selector: 'app-product',
  standalone: true,
  imports: [CommonModule, ThemeSharedModule, ReactiveFormsModule, CoreModule, PageModule],
  providers: [ListService],
  templateUrl: './product.html',
  styleUrl: './product.scss'
})
export class Product implements OnInit, OnDestroy{
  public readonly list = inject(ListService);
  private readonly productService = inject(ProductService);
  private readonly categoryService = inject(CategoryService);
  private readonly fb = inject(FormBuilder);

  // Data
  products = signal<PagedResultDto<ProductDto>>({ items: [], totalCount: 0 });
  categories = signal<CategoryDto[]>([]);
  
  // UI State
  isModalOpen = false;
  selectedId: string | null = null;

  // Form quản lý Product
  form = this.fb.group({
  categoryId: [null, [Validators.required]],
  name: ['', [Validators.required]],
  description: [''],
  price: [0, [Validators.min(0)]],
  stock: [0, [Validators.min(0)]],
  imageUrl: [''],
  cpu: [''],
  ram: [''],
  ssd: [''],
  vga: [''],
  display: [''],
  weight: [0, [Validators.min(0)]],
});

  // 1. Thêm biến lưu từ khóa tìm kiếm
  filter = '';
  selectedCategoryId: string | null = null; // Biến lưu Category ID đang lọc
  minPrice: number | null = null;
  maxPrice: number | null = null;
  private readonly searchSubject = new Subject<string>();
  private readonly destroy$ = new Subject<void>();

  constructor() {
    const streamCreator = (query) => 
      this.productService.getList({ 
        ...query, 
        filter: this.filter,
        categoryId: this.selectedCategoryId,
        minPrice: this.minPrice, // Truyền giá thấp nhất
        maxPrice: this.maxPrice  // Truyền giá cao nhất
      });

    this.list.hookToQuery(streamCreator).subscribe(response => {
      this.products.set(response);
    });

    this.categoryService.getList({ maxResultCount: 100 } as any).subscribe(res => {
    this.categories.set(res.items);
  });
  }

  // Thêm vào class Product trong file product.ts
resetFilters() {
  this.filter = '';
  this.selectedCategoryId = null;
  this.minPrice = null;
  this.maxPrice = null;
  this.list.get(); // Tải lại danh sách gốc
}

  // Hàm gọi khi thay đổi Dropdown lọc
  onCategoryFilterChange() {
    this.list.get(); 
  }

  // Hàm xử lý khi gõ phím
  onSearchInputChange(value: string) {
    this.filter = value;
    this.searchSubject.next(value);
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }
  ngOnInit(): void {
    // Thiết lập cơ chế Debounce
    this.searchSubject.pipe(
      debounceTime(500),         // Đợi 500ms sau khi người dùng ngừng gõ
      distinctUntilChanged(),    // Chỉ tìm kiếm nếu nội dung thực sự thay đổi
      takeUntil(this.destroy$)
    ).subscribe(() => {
      this.list.get();           // Gọi API lấy dữ liệu
    });
  }

  create() {
  this.selectedId = null;
  this.form.reset({ 
    price: 0, 
    stock: 0, 
    weight: 0,
    categoryId: null,
    cpu: '',
    ram: '',
    ssd: '',
    vga: '',
    display: '',
  });
  this.isModalOpen = true;
}

  edit(id: string) {
    this.productService.get(id).subscribe((product) => {
      this.selectedId = id;
      this.form.patchValue(product as any);
      this.isModalOpen = true;
    });
  }

  save() {
    if (this.form.invalid) return;

    const request = this.selectedId
      ? this.productService.update(this.selectedId, this.form.value as any)
      : this.productService.create(this.form.value as any);

    request.subscribe(() => {
      this.isModalOpen = false;
      this.list.get();
    });
  }

  delete(id: string) {
    this.productService.delete(id).subscribe(() => this.list.get());
  }

  getCategoryName(categoryId: string): string {
    return this.categories().find(c => c.id === categoryId)?.name || 'N/A';
  }

  // 3. Hàm xử lý khi người dùng nhấn tìm kiếm hoặc gõ phím
  onSearch() {
    this.list.get(); // Gọi lại ListService để thực hiện truy vấn mới với filter hiện tại
  }
}
