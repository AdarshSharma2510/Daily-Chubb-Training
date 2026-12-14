import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { CustomerDetails } from './customer-details/customer-details';
import { PurchaseOrder } from './purchase-order/purchase-order';

@Component({
  imports: [RouterOutlet, CustomerDetails, PurchaseOrder],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('CustomerAddress');
}
