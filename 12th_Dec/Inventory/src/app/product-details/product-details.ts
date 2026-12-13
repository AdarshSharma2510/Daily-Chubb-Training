import { Component } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { products } from '../products/products';

@Component({
  selector: 'app-product-details',
  imports: [RouterLink],
  templateUrl: './product-details.html',
  styleUrl: './product-details.css'
})
export class ProductDetails {

  product: any;

  constructor(private route: ActivatedRoute) {

    const id = Number(this.route.snapshot.paramMap.get('id'));

    this.product = products.find(p => p.id === id); 

  }
}