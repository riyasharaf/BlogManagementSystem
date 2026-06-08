import { Component, effect, inject, input } from '@angular/core';
import { BlogPostService } from '../services/blog-post-service';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MarkdownComponent } from 'ngx-markdown';
import { EditBlogPostRequest } from '../models/blogpost.model';
import { CategoryService } from '../../category/services/category-service';
import { Router } from '@angular/router';
import { ImageSelector } from '../../../shared/components/image-selector/image-selector';
import { ImageSelectorService } from '../../../shared/services/image-selector-service';

@Component({
  selector: 'app-edit-blogposts',
  imports: [ReactiveFormsModule , MarkdownComponent , ImageSelector],
  templateUrl: './edit-blogposts.html',
  styleUrl: './edit-blogposts.css',
})
export class EditBlogposts {
id = input<string>();
blogPostService = inject(BlogPostService);
private blogPostRef = this.blogPostService.getBlogPostById(this.id);
blogPostResponse = this.blogPostRef.value;
categoryService = inject(CategoryService);
router = inject(Router);
private categoriesResourceRef = this.categoryService.getAllCategories();
categoriesResponse = this.categoriesResourceRef.value;
imageSelectorService = inject(ImageSelectorService);



EditBlogPostForm = new FormGroup({
 title: new FormControl<string>('',{
  nonNullable: true , validators : [Validators.required ,Validators.maxLength(100) , Validators.minLength(10)]}) ,
 shortDescription : new FormControl<string>('',{
  nonNullable: true , validators : [Validators.required ,Validators.maxLength(500) , Validators.minLength(10)]}) ,
  content: new FormControl<string>('',{
  nonNullable: true , validators : [Validators.required , Validators.minLength(10)]}) ,
featuredImageUrl: new FormControl<string>('',{
  nonNullable: true , validators : [Validators.required ]}) ,
  urlHandle: new FormControl<string>('',{
  nonNullable: true , validators : [Validators.required ,Validators.maxLength(100) , Validators.minLength(10)]}) ,
 publishedDate: new FormControl<string>('', {
  nonNullable: true,
  validators: [Validators.required]
}),
  Author: new FormControl<string>('',{
  nonNullable: true , validators : [Validators.required ,Validators.maxLength(100) , Validators.minLength(10)]}) ,
  isVisible: new FormControl<boolean>(true,{
  nonNullable: true} ) ,
  categories: new FormControl<string[]>([]),
});
 
effectRef = effect(() => {
  if(this.blogPostResponse()){
  this.EditBlogPostForm.patchValue({
    title: this.blogPostResponse()?.title,
    shortDescription: this.blogPostResponse()?.shortDescription,
    Author: this.blogPostResponse()?.author,
    content: this.blogPostResponse()?.content,
    featuredImageUrl: this.blogPostResponse()?.featuredImageUrl,
    isVisible: this.blogPostResponse()?.isVisible,
   publishedDate: this.blogPostResponse()?.publishedDate
 ? new Date(this.blogPostResponse()!.publishedDate).toISOString().split('T')[0]
 : '',
    urlHandle: this.blogPostResponse()?.urlHandle,
    categories: this.blogPostResponse()?.categories.map(x => x.id),
  })
}
})

selectedImageEffectRef = effect(() => {
  const selectedImageurl = this.imageSelectorService.selectedImage();
 if(selectedImageurl){
  this.EditBlogPostForm.patchValue({
    featuredImageUrl : selectedImageurl,
  });
 }

})
onSubmit(){
  console.log("ID:", this.id());


const id = this.id();
  if(id && this.EditBlogPostForm.valid){
  const formRawValue = this.EditBlogPostForm.getRawValue();

  
  const requestDto : EditBlogPostRequest = {
    title : formRawValue.title,
    shortDescription: formRawValue.shortDescription,
    content: formRawValue.content,
    author: formRawValue.Author,
    featuredImageUrl: formRawValue.featuredImageUrl,
    isVisible: formRawValue.isVisible,
    urlHandle: formRawValue.urlHandle,
    publishedDate: new Date(formRawValue.publishedDate).toISOString(),
    categories: formRawValue.categories ?? [],
  };
  
  this.blogPostService.EditBlogPost(id, requestDto).subscribe({
    next: (response) => {
      this.router.navigate(['/admin/blogposts'])

    },
    error: () => {
      console.error('Something went wrong');
    }
  })
}}

onDelete(){
  const id = this.id();
  if(id){
    this.blogPostService.DeleteBlogPost(id).subscribe({
      next : (response) => {
        console.log(response);
        this.router.navigate(['/admin/blogposts'])
      },
      error : () => {
        console.error('Something went wrong');
      }
    })
  }
}

openImageSelector(){
this.imageSelectorService.displayImageSelector();
}

}
