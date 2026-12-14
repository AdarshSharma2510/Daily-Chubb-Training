import { Component } from '@angular/core';
import { JsonPipe } from '@angular/common';
import {
  ReactiveFormsModule,
  FormGroup,
  FormControl,
  FormArray,
  Validators
} from '@angular/forms';


@Component({
  imports: [JsonPipe, ReactiveFormsModule],
  selector: 'app-customer-details',
  styleUrl: './customer-details.css',
  templateUrl: './customer-details.html',
})
export class CustomerDetails {

  maxAddresses = 5;

  customerForm = new FormGroup({
    name : new FormControl('',Validators.required),

    mobileNumber: new FormControl('',Validators.required),

    address: new FormArray([
      new FormControl('', Validators.required)
    ])
  });

  get address(){
    return this.customerForm.controls.address;  
  }
  addAddress(){
    if (this.address.length < this.maxAddresses) {
      this.address.push(new FormControl('', Validators.required));
    }
  }
  removeAddress(index: number) {
    this.address.removeAt(index);
  }

  submitForm() {
    if (this.customerForm.valid) {
      console.log(this.customerForm.value);
    }
  }
}
