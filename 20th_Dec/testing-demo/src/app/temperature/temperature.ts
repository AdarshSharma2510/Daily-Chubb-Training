import { Component, signal } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-temperature',
  styleUrl: './temperature.css',
  templateUrl: './temperature.html',
})
export class Temperature {
  count = signal(24)

  increase(){
    if (this.count() >= 30) {
      return;
    }
    this.count.set(this.count() + 1);
  }
  decrease(){
    if (this.count() <= 16) {
      return;
    }
    this.count.set(this.count() - 1);
  } 
  reset(){
    this.count.set(24);
  }
}
