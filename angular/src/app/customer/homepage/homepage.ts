import { AuthService, ConfigStateService, BaseCoreModule } from '@abp/ng.core';
import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { Navbar } from 'src/app/component/navbar/navbar';
import { ProductCard } from 'src/app/component/product-card/product-card';
import { ProductDto } from 'src/app/proxy/products/models';
import { ProductService } from 'src/app/proxy/products/product.service';
import { Footer } from 'src/app/component/footer/footer';
import { HeroSection } from 'src/app/component/hero-section/hero-section';
import { CategoryService } from 'src/app/proxy/categories/category.service';

@Component({
  selector: 'app-homepage',
  standalone: true,
  imports: [CommonModule, Navbar, ProductCard, Footer, HeroSection, BaseCoreModule],
  templateUrl: './homepage.html',
  styleUrl: './homepage.scss',
})
export class Homepage implements OnInit {
  private readonly productService = inject(ProductService);
  private readonly categoryService = inject(CategoryService);

  products = signal<ProductDto[]>([]); // Sản phẩm mới nhất

  // Mảng chứa các nhóm sản phẩm theo danh mục
  categorySections = signal<{ categoryId: string; categoryName: string; products: ProductDto[] }[]>(
    [],
  );

  ngOnInit() {
    // 1. Lấy sản phẩm mới nhất (giữ nguyên)
    this.productService
      .getList({ maxResultCount: 8, sorting: 'creationTime DESC' } as any)
      .subscribe(res => {
        this.products.set(res.items);
      });

    // 2. Tự động tạo các khối sản phẩm theo toàn bộ danh mục
    this.categoryService.getList({ maxResultCount: 50 } as any).subscribe(res => {
      const allCategories = res.items;

      allCategories.forEach(cat => {
        this.productService
          .getList({
            maxResultCount: 4,
            categoryId: cat.id,
          } as any)
          .subscribe(productRes => {
            // Chỉ thêm vào danh sách hiển thị nếu danh mục đó có sản phẩm
            if (productRes.items.length > 0) {
              this.categorySections.update(sections => [
                ...sections,
                { categoryId: cat.id, categoryName: cat.name, products: productRes.items },
              ]);
            }
          });
      });
    });
  }
}
