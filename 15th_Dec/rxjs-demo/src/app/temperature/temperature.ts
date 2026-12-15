import { Component } from '@angular/core';
import { Observable, Subscription } from 'rxjs';

@Component({
  selector: 'app-temperature',
  imports: [],
  templateUrl: './temperature.html',
  styleUrl: './temperature.css'
})
export class Temperature {

  subscription?: Subscription;

  startObservable() {

    this.stopObservable();

    let observable = new Observable<number>(subscriber => {

      let timer = setInterval(() => {

        let temperature = Math.floor(Math.random() * 15) + 20;

        subscriber.next(temperature);

      }, 1000);

      return () => {
        clearInterval(timer); // SetInterval, ClearInterval, SetTimeout, ClearTimeout, SetImmediate, ClearImmediate, RequestAnimationFrame, CancelAnimationFrame
        console.log('Sensor stopped');
      };

    });

    this.subscription = observable.subscribe({

      next: temperature => {
        console.log('Temperature:', temperature);
      },

      error: err => {
        console.log('Error:', err);
      },

      complete: () => {
        console.log('Completed');
      }

    });

  }

  stopObservable() {

    this.subscription?.unsubscribe();

  }

}