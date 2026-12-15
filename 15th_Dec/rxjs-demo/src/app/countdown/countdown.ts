
import { Component } from '@angular/core';
import { Observable, Subscription } from 'rxjs';

@Component({
  selector: 'app-countdown',
  imports: [],
  templateUrl: './countdown.html',
  styleUrl: './countdown.css'
})
export class Countdown {

  count: number = 10;
  subscription?: Subscription;

  startCountdown() {

    if (this.subscription && !this.subscription.closed) {
      return;
    }

    if (this.count === 0) {
      return;
    }

    const countdown = new Observable<number>((subscriber) => {

      const timer = setInterval(() => {

        this.count--;

        subscriber.next(this.count);

        if (this.count === 0) {
          subscriber.complete();
        }

      }, 1000);

      // Cleanup when unsubscribed or completed
      return () => clearInterval(timer);

    });

    this.subscription = countdown.subscribe({

      next: (value) => {
        console.log("Remaining:", value);
      },

      complete: () => {
        console.log("Countdown Completed!");
      }

    });

  }

  stopCountdown() {
    this.subscription?.unsubscribe();
    this.subscription = undefined;
  }

  resetCountdown() {
    this.stopCountdown();
    this.count = 10;
  }

}
