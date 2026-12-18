import {
    AddRelatedFindingDto,
    DeleteRelatedFindingDto,
    Finding, Image, ImageDto, SimplifiedFindingDto,
    UpdateFindingDto,
    UserFindingDto,
    UserLink,
    type UserModel
} from "./generated-client.ts";
import {useNavigate, useParams} from "react-router-dom";
import {ChangeEvent, useEffect, useState} from "react";
import './App.css'
import {authClient, findingClient, imageClient, userLinkClient,} from "./api.ts";
import {DateField} from '@mui/x-date-pickers/DateField';
import {LocalizationProvider} from "@mui/x-date-pickers";
import {AdapterDayjs} from '@mui/x-date-pickers/AdapterDayjs';
import dayjs from "dayjs";
import {Dayjs} from "dayjs";

export default function FindingEditPage() {

    let {id} = useParams();

    const [finding, setFinding] = useState<Finding>();
    const [, setUser] = useState<UserModel | null>(null)

    const navigate = useNavigate();
    
    const [selectedUser, setSelectedUser] = useState<string | null>(null)
    const [allUsers, setAllUsers] = useState<UserLink[] | null>(null)
    const [relatedFindings, setRelatedFindings] = useState<SimplifiedFindingDto[]>([])
    const [simpFindings, setSimpFindings] = useState<SimplifiedFindingDto[]>([]) //we dont need the whole object, so dont bother fetching all of it
    const [selectedFinding, setSelectedFinding] = useState<string | null>(null)

    //error fields/booleans
    const [loading, setLoading] = useState<boolean>(true)
    const [loadFailed, setLoadFailed] = useState<boolean>(false)
    const [noAccess, setNoAccess] = useState<boolean>(false)
    const [isDev, setIsDev] = useState<boolean>(false)
    const [errorText, setErrorText] = useState<string>("")

    //fields
    const [findingDetails, setFindingDetails] = useState(finding?.details);
    const [titleField, setTitleField] = useState(finding?.title);
    const [assetField, setAssetField] = useState(finding?.affectedAsset);
    const [severityField, setSeverityField] = useState(finding?.severity);
    const severityList = ['Critical', 'High', 'Medium', 'Low'];
    const [statusField, setStatusField] = useState(finding?.status);
    const statusList = ['New', 'Triaged', 'In Progress', 'Remediated', 'Accepted Risk'];
    const [dueDateField, setDueDateField] = useState<Dayjs | null>(dayjs());
    const [defaultDate, setDefaultDate] = useState<Dayjs | null>(dayjs());

    //image related fields
    const [imgs, setImgs] = useState<Image[]>([])
    const [file, setFile] = useState<File>();
 


    useEffect(() => {

        authClient.getUserInfo()
            .then(result => {
                setUser(result);
                //if not authenticated or is an auditor
                if (!result?.isAuthenticated || ['Auditor'].includes(
                    result.additionalClaims?.app_roles ?? ''
                )) {
                    setNoAccess(true)
                }

                if (result.additionalClaims?.app_roles === 'Developer') {
                    setIsDev(true);
                }

            })
            .catch(() => {
                setNoAccess(true)
            })

        if (!noAccess) {
            console.log("ID: " + id);
            findingClient.getFindingWithId(id!).then(result => {
                setFinding(result);

                setFindingDetails(result.details);
                setTitleField(result.title);
                setAssetField(result.affectedAsset);
                setSeverityField(result.severity);
                setStatusField(result.status);
                if (result.dueDate != null) {
                    setDueDateField(dayjs(result.dueDate))
                    setDefaultDate(dayjs(result.dueDate))
                } else {
                    var today = dayjs();
                    setDueDateField(today);
                    setDefaultDate(today)
                }

            }).catch((err) => {
                console.log(err.message)
                setLoadFailed(true);
            })


            imageClient.getImagesFromFinding(id!).then((result) => {
                setImgs(result);
                console.log(result);
            }).catch((err) => {
                console.log(err.message);
                console.log(err);
            })


            userLinkClient.getAllUserLinks().then((result) => {
                setAllUsers(result)
            }).catch((err) => {
                console.log(err.message)
                setLoadFailed(true);
            })
            
            findingClient.getAllRelatedFindings(id!).then((result) => {
                console.log("related findings");
                console.log(result)
                setRelatedFindings(result);
            }).catch((err) => {
                console.log(err.message)
                //setLoadFailed(true);
            })

            findingClient.getAllSimplifiedFindings().then((result) => {
                setSimpFindings(result.filter(sf => sf.findingId != id!));
            }).catch((err) => {
                console.log(err.message)
                //setLoadFailed(true);
            })
            
            setLoading(false);
        
        }
    }, [])

    function createFindingObject() {

        let duedateAsDate: Date | null = null

        if (dueDateField != null && dueDateField.isAfter(Date.now())) {
            duedateAsDate = dueDateField.toDate(); //convert date to string and back to date so we only have date and no time
            duedateAsDate.setDate(duedateAsDate.getDate() + 1); //for some reason it kept saving this field as one day earlier, so im fixing it here
        }


        let newFinding: UpdateFindingDto = {
            findingId: finding!.findingId,
            title: titleField,
            details: findingDetails,
            affectedAsset: assetField,
            severity: severityField,
            status: statusField,
            dueDate: duedateAsDate == null ? undefined : duedateAsDate
        }

        return newFinding

    }

    async function updateFinding() {
        if (severityField != "" && severityField != "Select Severity"
            && titleField != "" && assetField != ""
            && findingDetails != "") {
            console.log("FIELDS NOT EMPTY")

            if (isDev) {
                console.log("YOU ARE A DEVELOPER")
                //if any field that dev can't access is not its default value...
                if (severityField != finding?.severity || titleField != finding?.title
                    || assetField != finding?.affectedAsset || dueDateField != defaultDate) {
                    setErrorText("developers are only allowed to change status and details")
                } else {
                    let newFinding: Finding = createFindingObject();
                    await findingClient.updateFinding(newFinding);
                }

            } else {
                console.log("updating finding")
                let newFinding: Finding = createFindingObject();
                console.log(newFinding)
                await findingClient.updateFinding(newFinding);
            }


        } else {
            setErrorText("one or more required fields are empty")
        }

    }

    async function assignUser() {
        if (isDev) {
            setErrorText("developers can't assign users to a finding")
            return;
        }
        if (selectedUser != null && finding != null) {
            console.log(selectedUser)

            var toSend: UserFindingDto = {
                userId: selectedUser,
                findingId: finding?.findingId
            }


            findingClient.assignUserToFinding(toSend).then().catch((err) => {
                console.log(err.message)
            })
        } else {
            console.log("one or more values are null")
            setErrorText("please select a user")
        }


    }

    async function removeUserFromFinding(userToRemove: string ) {
        if (isDev) {
            setErrorText("developers can't assign users to a finding")
            return;
        }
        if (userToRemove != null && finding != null) {
            console.log(userToRemove)

            var toSend: UserFindingDto = {
                userId: userToRemove,
                findingId: finding?.findingId
            }


            findingClient.removeUserFromFinding(toSend).then().catch((err) => {
                console.log(err.message)
            })
        } else {
            console.log("one or more values are null")
            setErrorText("please select a user")
        }
    }

    async function removeRelatedFinding(relatedId: string ) {
        
        if (relatedId != null && finding != null) {
            console.log(relatedId)

            var toSend: DeleteRelatedFindingDto = {
                finding1Id: relatedId,
                finding2Id: id!,
                comment: ""
            }

            findingClient.deleteRelatedFinding(toSend).then().catch((err) => {
                console.log(err.message)
            })
        } else {
            console.log("one or more values are null")
            setErrorText("related finding couldn't be removed, some values are null")
        }
    }

    async function addRelatedFinding() {

        if (selectedFinding != null && finding != null) {
            console.log(selectedFinding)
            
            if (relatedFindings.filter(rf => rf.findingId == selectedFinding).length > 0){
                setErrorText("finding already related to this finding")
                return;
            }

            var toSend: AddRelatedFindingDto = {
                finding1Id: selectedFinding,
                finding2Id: id!,
                comment: ""
            }

            findingClient.addRelatedFinding(toSend).then().catch((err) => {
                console.log(err.message)
            })
        } else {
            console.log("one or more values are null")
            setErrorText("related finding couldn't be added, some values are null")
        }
    }
    

    const onChange = (file: ChangeEvent) => {
        const { files } = file.target as HTMLInputElement;
        if (files && files.length !== 0) {
            setFile(files[0]);

        }
    }

    async function uploadImage(){
        
        if(file != null){
            
            let fileAsText = await file!.bytes()

            console.log(fileAsText?.toString())

            let img : ImageDto = {
                title: "test",
                image1: fileAsText?.toString(),
                findingId: id!
            };

            await imageClient.addImage(img).then(result => {
                console.log(result);
            }).catch((err ) => {
                console.log(err.message)
            })

        }
        
    }

    async function deleteImage(id: string){

        imageClient.deleteImage(id).then().catch((err ) => {
            console.log(err.message)
        });

    }
    
    if (loading) return <p role="alert">loading...</p>
    
    if (noAccess) return <p role="alert">You dont have access to edit this finding.</p>

    if (loadFailed) return <p role="alert">Could not load finding.</p>

    return <div>
        {finding != null ? <div>
            <p>{finding!.findingId}</p>

            <p>test</p>

            <h3>Title: </h3>
            <input defaultValue={finding.title} aria-label={'Title: '}
                   onChange={event => setTitleField(event.target.value)}></input>
            <h3>Details: </h3>
            <input defaultValue={finding.details} aria-label={'Details: '}
                   onChange={event => setFindingDetails(event.target.value)}></input>
            <h3>Affected Asset: </h3>
            <input defaultValue={finding.affectedAsset} aria-label={'Affected Asset: '}
                   onChange={event => setAssetField(event.target.value)}></input>
            <h3>Severity: </h3>
            <form>
                <select onChange={event => setSeverityField(event.target.value)} id={"severity-select"} name="severity"
                        aria-label={`Severity`} defaultValue={finding.severity}>
                    <option value="" disabled>Select Severity</option>
                    {severityList.map(sev => <option key={sev}>{sev}</option>)}
                </select>
            </form>
            <h3>Status: </h3>
            <form>
                <select onChange={event => setStatusField(event.target.value)} id={"status-select"} name="status"
                        aria-label={`Severity`} defaultValue={finding.status}>
                    <option value="" disabled>Select Severity</option>
                    {statusList.map(st => <option key={st}>{st}</option>)}
                </select>
            </form>

            <h3>Due Date (Optional): </h3>

            <LocalizationProvider dateAdapter={AdapterDayjs}>
                <DateField
                    label="DD-MM-YYYY"
                    value={dueDateField}
                    onChange={(newValue) => {
                        setDueDateField(newValue)
                    }}
                    format={"DD-MM-YYYY"}
                />
            </LocalizationProvider>

            <br/>
            <br/>

            <button onClick={async () => await updateFinding()}>Submit</button>

            <br/>
            <a className={"error-text"}>{errorText}</a>


            <h2>Assigned Users: </h2>
            {finding!.users != null && finding!.users.length > 0 ? <div className="user-roles-table">
                <table>
                    <thead>
                    <tr>
                        <th key={"email"} scope="col">Email</th>
                        <th key={"name"} scope="col">Display Name</th>
                        <th key={"remove"} scope="col">Remove</th>
                    </tr>
                    </thead>
                    <tbody>
                    {finding!.users.map(u => {

                        return (
                            <tr key={u.userId}>
                                <td>{u.email}</td>
                                <td>{u.displayName != null && u.displayName != "" ? u.displayName : "- no display name -"}</td>
                                <td>
                                    <button onClick={async () => {await removeUserFromFinding(u.userId!)}}>Remove</button>
                                </td>

                            </tr>
                        )
                    })}
                    </tbody>
                </table>
            </div> : <></>}

            <br/>

            {allUsers != null ?
                <div className={"sideways-div"}>
                    <form>
                        <select onChange={event => setSelectedUser(event.target.value)} id={"user-select"} name="user"
                                aria-label={`user-select`} defaultValue={""}>
                            <option value="" disabled>Select User</option>
                            {allUsers!.map(u => <option
                                value={u.userId}>{u.displayName != null ? u.displayName : u.email}</option>)}
                        </select>
                    </form>

                    <button onClick={() => assignUser()}>assign to finding</button>
                </div>
                : <></>}


            {imgs.length > 0 ? <div>
                    <h3>Images Attached: </h3>
                    {imgs.map(img => {
                      return <div>
                          <img src={"data:image/png;base64," + img.image1}/>
                          <button onClick={() => {deleteImage(img!.imageId!)}}>delete image</button>
                      </div> 
                    })}
                
                    
                </div>
                : <></>}

            <h2>attach new image:</h2>
            <input type={"file"} onChange={e => {onChange(e)}} />
            <button onClick={() => uploadImage()}>upload image</button>

            <h2>related findings:</h2>
            {simpFindings != null && simpFindings.length > 0 ?
                <div className={"sideways-div"}>
                    <form>
                        <select onChange={event => setSelectedFinding(event.target.value)} id={"find-select"} name="findings"
                                aria-label={`finding-select`} defaultValue={""}>
                            <option value="" disabled>Select Finding</option>
                            {simpFindings!.map(sf => 
                                <option
                                value={sf.findingId}>{sf.title}
                                </option>)}
                        </select>
                    </form>

                    <button onClick={() => addRelatedFinding()}>add related finding</button>
                </div>
                : <></>}
            {relatedFindings != null && relatedFindings.length > 0 ? <div className="user-roles-table">
                <table>
                    <thead>
                    <tr>
                        <th key={"title"} scope="col">Title</th>
                        <th key={"edit"} scope="col">Edit</th>
                        <th key={"remove"} scope="col">Remove</th>
                    </tr>
                    </thead>
                    <tbody>
                    {relatedFindings.map(f => {

                        return (
                            <tr key={f.findingId}>
                                <td>{f.title}</td>
                                <td> <button onClick={() => {
                                    navigate(`/finding/${f.findingId}`)
                                    navigate(0) //refreshes page, so will load new finding
                                }}>Edit</button> </td>
                                <td>
                                    <button onClick={() => {removeRelatedFinding(f.findingId!)}}>Remove</button>
                                </td>

                            </tr>
                        )
                    })}
                    </tbody>
                </table>
            </div> : <></>}
            
            
        </div> : <>not loaded yet</>}


    </div>

}