import { Component, inject } from '@angular/core';
import { Discount } from '../discount';
import { CurrencyPipe } from '@angular/common';

@Component({
  imports: [CurrencyPipe],
  selector: 'app-product',
  styleUrl: './product.css',
  templateUrl: './product.html',
})
export class Product {
  service = inject(Discount);

  price = 2000;

  final_price: number | null = null;

  calculate_final_price() {
    let discount = this.service.getDiscountPercentage();
    return this.final_price = this.price - (this.price * discount) / 100;
  }

}
