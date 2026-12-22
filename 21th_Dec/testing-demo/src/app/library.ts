import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class Library {

    private bookCount = 50;
    getAvailableBooks(): number {
        return this.bookCount;
    }

    addBooks(quantity : number) {
        if (quantity <= 0) {
            return 'Reject, count remains ' + this.bookCount;
        }

        this.bookCount += quantity;
        return this.bookCount;
    }

    borrowBooks(quantity : number){
        if (quantity <= 0) {
            throw new Error('Quantity must be greater than zero');
        }
        if (quantity > this.bookCount) {
            return 'Reject, count remains ' + this.bookCount;
        }
        this.bookCount -= quantity;
        return this.bookCount;
    }

    returnBooks(quantity : number){
        if (quantity <= 0) {
            throw new Error('Quantity must be greater than zero');
        }
        this.bookCount += quantity;
        return this.bookCount;
    }

    isAvailable(quantity : number){
        if (quantity <= 0) {
            throw new Error('Quantity must be greater than zero');
        }
        if (quantity <= this.bookCount) {
            return true;
        }
        return false;
    }   
}
