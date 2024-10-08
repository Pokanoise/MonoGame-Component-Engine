// Parameters that should be set from the program
float4x4 World; // World Matrix
float4x4 View; // View Matrix
float4x4 Projection; // Projection Matrix
float3 LightPosition; // in world space
float3 CameraPosition; // in world space
float Shininess; // scalar value
float3 AmbientColor;
float3 DiffuseColor;
float3 SpecularColor;
texture DiffuseTexture;

sampler DiffuseSampler = sampler_state
{
	Texture = <DiffuseTexture>;
	AddressU = Wrap;
	AddressV = Wrap;
};
// We create structs to help us manage the inputs/outputs
// to vertex and pixel shaders
struct VertexInput
{
    float4 Position : POSITION0; // Here, POSITION0 and NORMAL0
	float4 Normal : NORMAL0; // are called mnemonics
	float2 UV: TEXCOORD0;
};
// --- Per Vertex technique - Gouraud
// We will create an output struct for this technique
struct GouraudVertexOutput
{
    float4 Position : POSITION0;
	float3 Color : COLOR0;
};
// The Vertex shader
// We will perform all the lighting calculations here
GouraudVertexOutput GouraudVertex(VertexInput input)
{
	GouraudVertexOutput output; // create the output struct
	// First, do the transformations
    float4 worldPosition = mul(input.Position, World);
    float4 viewPosition = mul(worldPosition, View);
    output.Position = mul(viewPosition, Projection);
	// Now do the lighting computation. First calculate the directions
	float3 lightDirection = normalize(LightPosition - worldPosition.xyz);
	float3 viewDirection = normalize(CameraPosition - worldPosition.xyz);
	float3 worldNormal = mul(input.Normal, World);
	float3 reflectDirection = -reflect(lightDirection, worldNormal);
	// Now compute the light components
	float diffuse = max(dot(lightDirection, worldNormal), 0);
	float specular = pow(max(dot(reflectDirection, viewDirection), 0), Shininess);
	// Finally, save the color to the output struct
	output.Color = AmbientColor + diffuse * DiffuseColor + specular * SpecularColor;
    return output;
}
// The Pixel Shader
// All this function does is to pass through the color through 
float4 GouraudPixel(GouraudVertexOutput input) : COLOR0
{
    return float4(input.Color, 1);
}

// --- Per Pixel techniques - Phong, Blinn, Schlick
// We will need a different output struct for this
struct PhongVertexOutput
{
	float4 Position : POSITION0;
	float2 UV: TEXCOORD0;
	float4 WorldPosition : TEXCOORD1;
	float3 WorldNormal : TEXCOORD2;
};
// A common vertex shader for all the different techniques
PhongVertexOutput PhongVertex(VertexInput input)
{
	PhongVertexOutput output;
	// Do the transformations as before
	// Save the world position for use in the pixel shader
	output.WorldPosition = mul(input.Position, World);
	float4 viewPosition = mul(output.WorldPosition, View);
	output.Position = mul(viewPosition, Projection);
	// as well as the normal in world space
	output.WorldNormal = mul(input.Normal, World);
	output.UV = input.UV * 10;
	return output;
}
// The pixel shader performs the lighting
float4 PhongPixel(PhongVertexOutput input) : COLOR0
{
	// The lighting operation, same as in the Gouraud vertex method
	float3 lightDirection = normalize(LightPosition - input.WorldPosition.xyz);
	float3 viewDirection = normalize(CameraPosition - input.WorldPosition.xyz);
	// Need to normalize my incoming normal, length could be less than 1
	input.WorldNormal = normalize(input.WorldNormal);
	float3 reflectDirection = -reflect(lightDirection, input.WorldNormal);
	// Now, compute the lighint components
	float diffuse = max(dot(lightDirection, input.WorldNormal), 0) * tex2D(DiffuseSampler, input.UV);
	float specular = pow(max(dot(reflectDirection, viewDirection), 0), Shininess);
	return float4(AmbientColor + diffuse * DiffuseColor + specular * SpecularColor, 1);
}

float4 BlinnPixel(PhongVertexOutput input) : COLOR0
{
    // Calculate light and view directions
    float3 lightDirection = normalize(LightPosition - input.WorldPosition.xyz);
    float3 viewDirection = normalize(CameraPosition - input.WorldPosition.xyz);
    
    // Normalize the normal vector
    input.WorldNormal = normalize(input.WorldNormal);
    
    // Calculate the halfway vector
    float3 halfwayDir = normalize(lightDirection + viewDirection);
    
    // Compute lighting components
    float diffuse = max(dot(lightDirection, input.WorldNormal), 0) * tex2D(DiffuseSampler, input.UV);
    float specular = pow(max(dot(halfwayDir, input.WorldNormal), 0), Shininess);
    
    return float4(AmbientColor + diffuse * DiffuseColor + specular * SpecularColor, 1);
}

float4 SchlickPixel(PhongVertexOutput input) : COLOR0
{
    // Calculate light and view directions
    float3 lightDirection = normalize(LightPosition - input.WorldPosition.xyz);
    float3 viewDirection = normalize(CameraPosition - input.WorldPosition.xyz);
    
    // Normalize the normal vector
    input.WorldNormal = normalize(input.WorldNormal);
    
    // Calculate the reflection vector
    float3 reflectDirection = -reflect(lightDirection, input.WorldNormal);
    
    // Schlick's approximation for specular reflection
    float t = max(dot(reflectDirection, viewDirection), 0); // t = R · V
    float s = 0.5; // This can be tweaked as needed
    float specular = t / (s + t - t * s);
    
    // Compute the diffuse component
    float diffuse = max(dot(lightDirection, input.WorldNormal), 0) * tex2D(DiffuseSampler, input.UV);
    
    return float4(AmbientColor + diffuse * DiffuseColor + specular * SpecularColor, 1);
}


// Now the different techniques
technique Gouraud
{
    pass Pass1
    {
		VertexShader = compile vs_4_0 GouraudVertex();
		PixelShader = compile ps_4_0 GouraudPixel();
    }
}
technique Phong
{
	pass Pass1
	{
		VertexShader = compile vs_4_0 PhongVertex();
        PixelShader = compile ps_4_0 PhongPixel();
    }
}

technique Blinn
{
    pass Pass1
    {
        VertexShader = compile vs_4_0 PhongVertex();
        PixelShader = compile ps_4_0 BlinnPixel();
    }
}

technique Schlick
{
    pass Pass1
    {
        VertexShader = compile vs_4_0 PhongVertex();
        PixelShader = compile ps_4_0 SchlickPixel();
    }
}

