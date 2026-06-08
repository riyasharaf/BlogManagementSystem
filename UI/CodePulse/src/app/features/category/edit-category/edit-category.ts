import { Component, effect, inject, input } from '@angular/core';
import { CategoryService } from '../services/category-service';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { EditCategoryRequest } from '../models/category.model';
import { Router } from '@angular/router';

@Component({
  selector: 'app-edit-category',
  imports: [ReactiveFormsModule],
  templateUrl: './edit-category.html',
  styleUrl: './edit-category.css',
})
export class EditCategory {

  constructor(){
    effect(() => {
      if(this.categoryService.UpdateCategoryStatus() === 'success'){
       this.categoryService.UpdateCategoryStatus.set('idle');
        this.router.navigate(['/admin/categories']);
      }

       if(this.categoryService.UpdateCategoryStatus() === 'error'){
        console.log('Something went wrong!');
      }
    });
  }
  id = input<string>();
  private categoryService = inject(CategoryService);
  private router = inject(Router);

  categoryResourceRef = this.categoryService.getCategoryById(this.id);
  categoryResponse = this.categoryResourceRef.value;

EditCategoryFormGroup = new FormGroup({
  name: new FormControl<string>('' , {
    nonNullable: true ,
     validators: [Validators.required , Validators.maxLength(100)],
    }),
  urlHandle: new FormControl<string>('' ,{nonNullable: true
     ,validators: [Validators.required , Validators.maxLength(100)],
    }),

})

get nameFormControl(){
  return this.EditCategoryFormGroup.controls.name;

}

get urlHandleFormControl(){
  return this.EditCategoryFormGroup.controls.urlHandle;
}

effectRef = effect(() => {
  this.EditCategoryFormGroup.controls.name.patchValue(this.categoryResponse()?.name ?? '');
  this.EditCategoryFormGroup.controls.urlHandle.patchValue(this.categoryResponse()?.urlHandle ?? '');
  
})

OnSubmit(){
  const id = this.id();
  if(!this.EditCategoryFormGroup.valid || !id){
    return;
  }
 const formRawVal = this.EditCategoryFormGroup.getRawValue();
 const updateCategoryDto: EditCategoryRequest = {
  name: formRawVal.name,
  urlHandle : formRawVal.urlHandle,
 } 

this.categoryService.updateCategory(id , updateCategoryDto );
}

deleteCategory(){
  const id = this.id();
  if(!id){
    return;
  }

  this.categoryService.deleteCategory(id).subscribe({
    next: () => {
       this.router.navigate(['/admin/categories']);
    },
    error: () =>{
      console.log('error');
    },
  });
}
}
 