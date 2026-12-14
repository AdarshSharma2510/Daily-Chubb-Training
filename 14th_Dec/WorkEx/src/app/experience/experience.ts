import { Component } from '@angular/core';
import {
  ReactiveFormsModule,
  FormGroup,
  FormControl,
  FormArray,
  Validators
} from '@angular/forms';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-experience',
  styleUrl: './experience.css',
  templateUrl: './experience.html',
})
export class Experience {
  experienceForm = new FormGroup({
    employeeName : new FormControl('',Validators.required),
    email : new FormControl('',[Validators.required, Validators.email]),

    experience : new FormArray([
      new FormGroup({
        companyName : new FormControl('', Validators.required),
        designation : new FormControl('', Validators.required),
        years : new FormControl('', Validators.required),
        previous_salary : new FormControl('',Validators.required)

      })
    ])
  });

  get experience()
  {
    return this.experienceForm.controls.experience;
  }

  addExperience(){
    this.experience.push(
      new FormGroup({
        companyName : new FormControl('', Validators.required),
        designation : new FormControl('', Validators.required),
        years : new FormControl('', Validators.required),
        previous_salary : new FormControl('', Validators.required)
      })
    );
  }
  removeExperience(index : number)
  {
    this.experience.removeAt(index);
  }
  get totalCompanies()
  {
    return this.experience.length;
  }
  get totalExperience(){
    let sum = 0;
    for (let group of this.experience.controls){
      sum += Number(group.value.years) || 0;
    }
    return sum;
  }

  onSubmit(){
    if(this.experienceForm.valid)
    {
      console.log(this.experienceForm.value);
    }
    else{
      this.experienceForm.markAllAsTouched();
    }
  }
}
