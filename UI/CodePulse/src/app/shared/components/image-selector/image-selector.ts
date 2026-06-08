import { Component, inject, signal } from '@angular/core';
import { ImageSelectorService } from '../../services/image-selector-service';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { JsonPipe } from '@angular/common';
import { BlogImage } from '../../models/image.model';
@Component({
  selector: 'app-image-selector',
  imports: [ReactiveFormsModule ],
  templateUrl: './image-selector.html',
  styleUrl: './image-selector.css',
})
export class ImageSelector {
private imageSelectorService = inject(ImageSelectorService);
id = signal<string | undefined>(undefined);
showImageSelector = this.imageSelectorService.showImageSelector;

imagesRef = this.imageSelectorService.getAllImages(this.id);
isLoading = this.imagesRef.isLoading;
images = this.imagesRef.value;


HideImageSelector(){
  this.imageSelectorService.hideImageSelector();
}

imageSelectorUploadForm = new FormGroup({
  
  file : new FormControl<File|null| undefined>(null , {
    nonNullable: true, validators: [Validators.required]
  }),
  name : new FormControl<string>('' , {
    nonNullable: true , validators: [Validators.required , Validators.maxLength(100)]
  }),
  title: new FormControl<string>('' , {
    nonNullable: true , validators: [Validators.required,  Validators.maxLength(100)]
  }),
  
});

hideImageSelector(){
  this.imageSelectorService.hideImageSelector();
}

onFileSelected(event : Event){
  const input = event.target as HTMLInputElement;
  if(!input.files || input.files.length ===0){
    return;
  }

  const file = input.files[0];
  this.imageSelectorUploadForm.patchValue({
    file : file
  })

}

onSubmit(){
  if(this.imageSelectorUploadForm.valid){

    const raqval = this.imageSelectorUploadForm.getRawValue();
    this.imageSelectorService.uploadImage(raqval.file!,
      raqval.name,
      raqval.title
    ).subscribe({
      next : (response) => {
       this.id.set(response.id);
       this.imageSelectorUploadForm.reset(); 
      },
      error: () =>  {
       console.log('Something went wrong!');
      }
    })


  }
}




selectImage(image : BlogImage){
this.imageSelectorService.onselectImage(image.url);
}
}
