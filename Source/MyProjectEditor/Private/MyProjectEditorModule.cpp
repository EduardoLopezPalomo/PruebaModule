
#include "MyProjectEditorModule.h"

#define LOCTEXT_NAMESPACE "MyProjectEditorModule"

void MyProjectEditorModule::StartupModule() {
	UE_LOG(LogTemp, Warning, TEXT("Se ha cargado"));
}

void MyProjectEditorModule::ShutdownModule() {
	UE_LOG(LogTemp, Warning, TEXT("Se ha descargado"));
}

IMPLEMENT_MODULE(MyProjectEditorModule, MyProjectEditor)

#undef LOCTEXT_NAMESPACE