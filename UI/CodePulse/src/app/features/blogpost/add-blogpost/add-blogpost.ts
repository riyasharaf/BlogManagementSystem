import { Component, effect, inject } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { BlogPostService } from '../services/blog-post-service';
import { AddBlogPostRequest } from '../models/blogpost.model';
import { from } from 'rxjs';
import { Router } from '@angular/router';
import { MarkdownComponent } from 'ngx-markdown';
import { CategoryService } from '../../category/services/category-service';
import { ImageSelectorService } from '../../../shared/services/image-selector-service';

@Component({
  selector: 'app-add-blogpost',
  imports: [ReactiveFormsModule , MarkdownComponent],
  templateUrl: './add-blogpost.html',
  styleUrl: './add-blogpost.css',
})
export class AddBlogpost {
blogPostService = inject(BlogPostService);
categoryService = inject(CategoryService);
router = inject(Router);
private categoriesResourceRef = this.categoryService.getAllCategories();
categoriesResponse = this.categoriesResourceRef.value;
imageSelectorservice = inject(ImageSelectorService);

addBlogPostForm = new FormGroup({
 title: new FormControl<string>('',{
  nonNullable: true , validators : [Validators.required ,Validators.maxLength(100) , Validators.minLength(10)]}) ,
 shortDescription : new FormControl<string>('',{
  nonNullable: true , validators : [Validators.required ,Validators.maxLength(500) , Validators.minLength(10)]}) ,
  content: new FormControl<string>('',{
  nonNullable: true , validators : [Validators.required , Validators.minLength(10)]}) ,
featuredImageUrl: new FormControl<string>('',{
  nonNullable: true , validators : [Validators.required ,Validators.maxLength(100)]}) ,
  urlHandle: new FormControl<string>('',{
  nonNullable: true , validators : [Validators.required ,Validators.maxLength(100) , Validators.minLength(10)]}) ,
  publishedDate: new FormControl<Date>(new Date(),{
  nonNullable: true , validators : [Validators.required ]}) ,
  Author: new FormControl<string>('',{
  nonNullable: true , validators : [Validators.required ,Validators.maxLength(100) , Validators.minLength(10)]}) ,
  isVisible: new FormControl<boolean>(true,{
  nonNullable: true} ) ,
  categories: new FormControl<string[]>([]),
});


selectedImageEffectRef = effect(() => {
  const selectedImageurl = this.imageSelectorservice.selectedImage();
 if(selectedImageurl){
  this.addBlogPostForm.patchValue({
    featuredImageUrl : selectedImageurl,
  });
 }

})

onSubmit(){
  const formRawValue = this.addBlogPostForm.getRawValue();
  
  const requestDto : AddBlogPostRequest = {
    title : formRawValue.title,
    shortDescription: formRawValue.shortDescription,
    content: formRawValue.content,
    author: formRawValue.Author,
    featuredImageUrl: formRawValue.featuredImageUrl,
    isVisible: formRawValue.isVisible,
    urlHandle: formRawValue.urlHandle,
    publishedDate: new Date(formRawValue.publishedDate),
    categories: formRawValue.categories ?? [],
  };
  
  this.blogPostService.createBlogPost(requestDto).subscribe({
    next: (response) => {
      console.log(response);
      //navigate to add blogpost list
      this.router.navigate(['/admin/blogposts'])
    },
    error: () => {
          console.error('Something went wrong');
    }
  });
}
}
