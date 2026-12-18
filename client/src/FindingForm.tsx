import {ChangeEvent, useEffect, useState} from "react";
import {FindingClient, FindingDto, ImageDto} from "./generated-client.ts";
import {useAtom} from "jotai";
import {userAtom} from "./atoms.ts";
import './App.css'
import {imageClient} from "./api.ts";
import {Buffer} from "buffer";

const apiUrl = 'http://localhost:5001';

const findingClient = new FindingClient(apiUrl, {
    fetch(url: RequestInfo, init?: RequestInit): Promise<Response> {
        return window.fetch(url, {...init});
    }
});

export default function Findingform(){
    
    const [findingDetails, setFindingDetails] = useState("");
    const [titleField, setTitleField] = useState("");
    const [assetField, setAssetField] = useState("");
    const [severityField, setSeverityField] = useState("");
    const severityList = ['Critical', 'High', 'Medium', 'Low'];
    const [externalEmail, setExternalEmail] = useState("");

    const [file, setFile] = useState<File>();
    const [fileBytes, setFileBytes] = useState<string>();
    
    const [successText, setSuccessText] = useState<string>("");
    const [errorText, setErrorText] = useState<string>("");


    const [user] = useAtom(userAtom)
    
    useEffect(() => {
        if(user != null ){
            console.log("Found user!")
        } else {
            console.log("couldn't find user, assuming this is external reporter")
        }
        
    },[])
    
    useEffect(() => {
        
        const setBytes = async () => {
            let bytes = await file!.bytes();
            console.log("IMG BYTES: " + bytes.toString());
            //let byteValues = bytes.toString().substring(0, bytes.toString().length).split(",");
            
            
            
            const encodedString = Buffer.from(bytes).toString('base64');
            setFileBytes(encodedString);
        }
        
        setBytes();
        
    }, [file])
    
    function createFindingObject(){
        
        let userId = ""
        if(user != null && user.isAuthenticated){
            userId = user!.additionalClaims!["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"];
        }

        let finding: FindingDto = {
            findingId: crypto.randomUUID(),
            title: titleField,
            details: findingDetails,
            affectedAsset: assetField,
            severity: severityField,
            status: 'New',
            creatorId: userId == "" ? undefined : userId,
            reporterEmail: externalEmail,
        }
        
        return finding
        
    }
    
    async function createFinding(){
        if(severityField != "" && severityField != "Select Severity" 
            && titleField != "" && assetField != ""
            && findingDetails != ""){
            let finding: FindingDto = createFindingObject();
            await findingClient.addFinding(finding).then(() => {
                setSuccessText("Finding \" " + finding.title + " \" successfully added");
                setErrorText("");
            }).catch((err) => {
                setSuccessText("");
                setErrorText("Error adding finding: " + err.message)
                console.log(err)
                return;
            });
            
            if(file != null){
               await uploadImage(finding)
            }
            
            
        } else {
            setSuccessText("");
            setErrorText("please ensure all fields are filled out");
        }
        
    }

    const onChange = (file: ChangeEvent) => {
        const { files } = file.target as HTMLInputElement;
        if (files && files.length !== 0) {
            setFile(files[0]);
        }
    }
    
    async function uploadImage(finding : FindingDto){
        
        let fileAsText = await file!.bytes()
        
        console.log(fileAsText?.toString())
        
        let img : ImageDto = {
            title: "test",
            image1: fileAsText?.toString(),
            findingId: finding.findingId
        };
        
        await imageClient.addImage(img).then(result => {
            console.log(result);
        }).catch((err ) => {
            console.log(err.message)
            setErrorText("Error saving image (finding was saved fine). error message: " + err.message);
        })
        
    }
    
    
    
    return <div className={"finding-form-div"}>

        {user != null && user.isAuthenticated ? 
            (
                <h1>Report your findings here, {user.name}</h1>
            ) : 
            (
                <div>
                    <h3>Email: </h3>
                    <input aria-label={'Email: '} onChange={event => setExternalEmail(event.target.value) }></input>
                </div>
            )
        }
        
        <h3>Title: </h3>
        <input aria-label={'Title: '} onChange={event => setTitleField(event.target.value) }></input>
        <h3>Details: </h3>
        <input aria-label={'Details: '} onChange={event => setFindingDetails(event.target.value) }></input>
        <h3>Affected Asset: </h3>
        <input aria-label={'Affected Asset: '} onChange={event => setAssetField(event.target.value) }></input>
        <h3>Severity: </h3>
        <form >
            <select onChange={event => setSeverityField(event.target.value)} id={"severity-select"} name="severity" aria-label={`Severity`} defaultValue="">
                <option value="" disabled>Select Severity</option>
                {severityList.map(sev => <option key={sev}>{sev}</option>)}
            </select>
        </form>

        <br/>
        <input type={"file"} onChange={e => {onChange(e)}} />

        {fileBytes != null ? <img src={"data:image/png;base64," + fileBytes}/> : <></>}

        <br/>

        <button onClick={async () => await createFinding()}>Submit</button>
        
        <p className={"success-text"}>{successText}</p>
        <p className={"error-text"}>{errorText}</p>
        
        
        
    </div>
    
    
}
