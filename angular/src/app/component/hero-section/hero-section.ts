import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { NgbCarousel, NgbCarouselModule } from '@ng-bootstrap/ng-bootstrap';

@Component({
  selector: 'app-hero-section',
  imports: [CommonModule, NgbCarouselModule],
  templateUrl: './hero-section.html',
  styleUrl: './hero-section.scss',
})
export class HeroSection {
  banners = [
    {
      image: 'https://laptop88.vn/media/banner/PMAX-Victus16_747x3502.jpg',
    },
    {
      image: 'https://laptop88.vn/media/banner/Banner-AsusExpertbook_747x350.jpg',
    },
    {
      image: 'https://laptop88.vn/media/banner/Baner-LenovoLOQ_747x350-moi.jpg',
    },
    {
      image: 'https://laptop88.vn/media/banner/Baner-Legion2025_747x350.jpg',
    },
  ];
}
