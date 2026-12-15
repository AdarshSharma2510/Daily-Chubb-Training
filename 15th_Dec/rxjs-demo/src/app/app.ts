import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Rxjs } from './rxjs/rxjs'; 
import { StockMarket } from './stock-market/stock-market';
import { Temperature } from './temperature/temperature';
import { Countdown } from './countdown/countdown';
import { OfFrom } from './of-from/of-from';

@Component({
  imports: [RouterOutlet, Rxjs, StockMarket, Temperature, Countdown, OfFrom],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  // protected readonly title = signal('rxjs-demo');
}
