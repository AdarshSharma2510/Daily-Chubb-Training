import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-subscriber',
  imports: [CommonModule],
  templateUrl: './subscriber.html',
  styleUrls: './subscriber.css'
})
export class Subscriber {

  startObservable() {

let subject = new Subject<number>();

subject. subscribe(value => {
console.log('Subscriber 1:', value);
});

subject.next(10);
subject.next(20);

subject. subscribe(value => {
console.log('Subscriber 2:', value);
});

subject.next(30);
subject.next(40);

subject.complete();

  }
}