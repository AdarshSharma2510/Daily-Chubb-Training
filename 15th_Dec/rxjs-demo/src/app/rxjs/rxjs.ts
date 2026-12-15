import { Component } from '@angular/core';
import { Observable, timeout } from 'rxjs';

@Component({
  selector: 'app-rxjs',
  imports: [],
  templateUrl: './rxjs.html',
  styleUrl: './rxjs.css'
})
export class Rxjs {

  startObservable() {

  let observable = new Observable<number>(subscriber => {

    subscriber.next(10);
    subscriber.next(20);
    subscriber.error('Something went wrong');
    subscriber.next(30);

    subscriber.complete();

  });

  observable.subscribe({

    next: value => {
      console.log('Received:', value);
    },

    error: err => {
      console.log('Error:', err);
    },

    complete: () => {
      console.log('Execution completed');
    }

  });

}

  }