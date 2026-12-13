import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { products } from '../products/products';

@Component({
  selector: 'app-product-list',
  imports: [RouterLink],
  templateUrl: './product-list.html',
  styleUrl: './product-list.css'
})
export class ProductList {
  productList = products;
}